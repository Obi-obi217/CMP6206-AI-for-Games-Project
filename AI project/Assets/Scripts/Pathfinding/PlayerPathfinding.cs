using System.Collections.Generic;
using UnityEngine;

public class PlayerPathfinding : MonoBehaviour
{
    public Pathfinding pathfinding;
    public Grid grid;
    public Transform exitTarget;
    public Transform retreatTarget;

    [Header("Retreat Search")]
    public float retreatSearchRadius = 10f;
    public int candidateSamples = 24;

    public float moveSpeed = 5f;
    public float reachDistance = 0.15f;
    public bool canMove = true;

    List<Node> path;
    Transform activeTarget;
    int index;
    bool isRetreating;

    void Awake()
    {
        if (pathfinding == null)
            pathfinding = FindFirstObjectByType<Pathfinding>();
        if (grid == null)
            grid = FindFirstObjectByType<Grid>();
    }

    void Start()
    {
        if (exitTarget != null)
            GoToTarget(exitTarget);
    }

    void Update()
    {
        if (!canMove || pathfinding == null || activeTarget == null)
            return;

        if (path == null || index >= path.Count)
            return;

        Vector3 goal = path[index].worldPos;
        goal.y = transform.position.y;

        transform.position = Vector3.MoveTowards(transform.position, goal, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, goal) <= reachDistance)
            index++;
    }

    public void SetCanMove(bool allowed)
    {
        canMove = allowed;
        if (!canMove)
            moveSpeed = 0f;
    }

    public void StopMovement()
    {
        canMove = false;
        moveSpeed = 0f;
        path = null;
        index = 0;
    }

    public void Retreat(Transform safeSpot = null)
    {
        isRetreating = true;

        if (safeSpot != null)
        {
            GoToTarget(safeSpot);
            return;
        }

        if (TryFindSafestGridSpot(out Vector3 bestSpot))
        {
            GoToPosition(bestSpot);
            return;
        }

        if (retreatTarget != null)
            GoToTarget(retreatTarget);
    }

    public void ResumeExit()
    {
        if (!isRetreating && activeTarget == exitTarget && path != null && index < path.Count)
            return;

        isRetreating = false;
        if (exitTarget != null)
            GoToTarget(exitTarget);
    }

    public void GoToTarget(Transform newTarget)
    {
        activeTarget = newTarget;
        if (newTarget == null)
        {
            path = null;
            index = 0;
            return;
        }

        GoToPosition(newTarget.position);
    }

    public void GoToPosition(Vector3 worldPos)
    {
        if (pathfinding == null)
            return;

        index = 0;
        path = pathfinding.FindPath(transform.position, worldPos);
        Debug.Log($"Path node count: {(path != null ? path.Count : 0)}");
    }

    private bool TryFindSafestGridSpot(out Vector3 bestSpot)
    {
        bestSpot = transform.position;
        if (grid == null || pathfinding == null)
            return false;

        List<Vector3> guardPositions = GetGuardPositions();
        float currentMinGuardSq = GetMinGuardDistanceSq(transform.position, guardPositions);
        float bestScore = float.NegativeInfinity;
        bool found = false;

        for (int i = 0; i < candidateSamples; i++)
        {
            if (!grid.TryGetRandomWalkablePoint(transform.position, retreatSearchRadius, out Vector3 candidate))
                continue;

            List<Node> testPath = pathfinding.FindPath(transform.position, candidate);
            if (testPath == null || testPath.Count == 0)
                continue;

            float minGuardDistSq = GetMinGuardDistanceSq(candidate, guardPositions);
            float score = minGuardDistSq + (minGuardDistSq - currentMinGuardSq) * 0.25f;

            if (score > bestScore)
            {
                bestScore = score;
                bestSpot = candidate;
                found = true;
            }
        }

        return found;
    }

    private List<Vector3> GetGuardPositions()
    {
        List<Vector3> positions = new List<Vector3>();

        Blind[] blindGuards = FindObjectsByType<Blind>(FindObjectsSortMode.None);
        for (int i = 0; i < blindGuards.Length; i++)
            positions.Add(blindGuards[i].transform.position);

        Deaf[] deafGuards = FindObjectsByType<Deaf>(FindObjectsSortMode.None);
        for (int i = 0; i < deafGuards.Length; i++)
            positions.Add(deafGuards[i].transform.position);

        return positions;
    }

    private float GetMinGuardDistanceSq(Vector3 point, List<Vector3> guardPositions)
    {
        if (guardPositions.Count == 0)
            return 0f;

        float minSq = float.PositiveInfinity;
        for (int i = 0; i < guardPositions.Count; i++)
        {
            float dSq = (point - guardPositions[i]).sqrMagnitude;
            if (dSq < minSq)
                minSq = dSq;
        }
        return minSq;
    }
}