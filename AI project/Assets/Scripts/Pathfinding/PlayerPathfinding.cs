using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPathfinding : MonoBehaviour
{
    public Pathfinding pathfinding;
    public Transform target;

    public float moveSpeed = 5f;
    public float waypointReachDistance = 0.15f;
    public float repathInterval = 0.25f;

    private Grid grid;
    private List<Node> currentPath;
    private int targetIndex;
    private Vector3 lastTargetPos;
    private float repathTimer;

    private void Awake()
    {
        EnsureReferences();
    }

    private void Start()
    {
        EnsureReferences();

        if (target != null)
        {
            RequestPath(target.position);
        }
    }

    private void Update()
    {
        EnsureReferences();
        if (pathfinding == null)
            return;

        if (target != null)
        {
            repathTimer += Time.deltaTime;
            bool hasPath = currentPath != null && targetIndex < currentPath.Count;
            bool targetMoved = Vector3.Distance(lastTargetPos, target.position) > 0.25f;

            if (repathTimer >= repathInterval && (targetMoved || !hasPath))
            {
                repathTimer = 0f;
                RequestPath(target.position);
            }
        }

        FollowPath();
    }

    private void EnsureReferences()
    {
        if (pathfinding == null)
        {
            pathfinding = GetComponent<Pathfinding>() ?? FindFirstObjectByType<Pathfinding>();
        }

        if (grid == null && pathfinding != null)
        {
            grid = pathfinding.GetComponent<Grid>() ?? FindFirstObjectByType<Grid>();
        }
    }

    public void RequestPath(Vector3 destination)
    {
        EnsureReferences();
        if (pathfinding == null)
            return;

        lastTargetPos = destination;
        pathfinding.FindPath(transform.position, destination);

        if (grid != null && grid.path != null && grid.path.Count > 0)
        {
            currentPath = new List<Node>(grid.path);
            targetIndex = 0;
        }
        else
        {
            currentPath = null;
            targetIndex = 0;
        }
    }

    public void ClearPath()
    {
        currentPath = null;
        targetIndex = 0;
        repathTimer = 0f;
    }

    private void FollowPath()
    {
        if (moveSpeed <= 0f || currentPath == null || targetIndex >= currentPath.Count)
            return;

        Vector3 waypointPos = currentPath[targetIndex].worldPos;
        waypointPos.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            waypointPos,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, waypointPos) <= waypointReachDistance)
        {
            targetIndex++;
            if (targetIndex >= currentPath.Count)
            {
                currentPath = null;
                targetIndex = 0;
            }
        }
    }
}