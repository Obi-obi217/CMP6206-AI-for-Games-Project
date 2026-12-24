using System.Collections.Generic;
using UnityEngine;

public class Blind : MonoBehaviour
{
    public Pathfinding pathfinding;
    public Grid grid;

    public float roamRadius = 12f;
    public float roamSpeed = 3f;
    public float arriveThreshold = 0.25f;

    public float alertPauseTime = 0.75f;
    public float investigateSpeed = 6f;
    public float searchRadius = 4f;
    public float searchSpeed = 3.5f;
    public int searchChecks = 2;
    public float returnSpeed = 4f;
    public float searchWaitTime = 2f;
    public float catchRadius = 1.1f;

    private Hearing hearingComp;
    private StateManager sm = new StateManager();

    int stateIndex = 0;
    public bool heardSound = false;
    float timer = 0f;

    Vector3 previousPosition;
    Vector3 soundCenter;
    Vector3 searchTarget;

    List<Node> activePath;
    int pathIndex;
    float currentSpeed;
    bool hasActivePath = false;

    bool hasSearchTarget = false;
    bool hasArrivedNew = false;
    bool hasArrivedOld = false;
    int searchesCompleted = 0;

    void Awake()
    {
        if (pathfinding == null) pathfinding = FindFirstObjectByType<Pathfinding>();
        if (grid == null) grid = FindAnyObjectByType<Grid>();
    }

    void Start()
    {
        hearingComp = GetComponent<Hearing>();
        sm.ChangeState(new IdleState(this));
        stateIndex = 0;
        Debug.Log("Entering Idle State");
    }

    void Update()
    {
        sm.Update();

        // Idle (0): keep picking random walkable points on the grid and walking to them
        if (stateIndex == 0 && !heardSound)
        {
            if (!hasActivePath || activePath == null || pathIndex >= activePath.Count)
            {
                PickNextRoamPoint();
            }

            FollowActivePath();
        }

        // Alerted (1): brief stop before moving to investigate sound
        if (stateIndex == 1)
        {
            timer += Time.deltaTime;

            if (timer >= alertPauseTime)
            {
                timer = 0f;
                heardSound = false;
                hasArrivedNew = false;

                if (hearingComp != null)
                {
                    soundCenter = hearingComp.lastHeardPosition;
                }

                sm.ChangeState(new InvestigateState(this));
                stateIndex = 2;
                Debug.Log("Entering Investigate State");

                StartPathTo(soundCenter, investigateSpeed);
            }
        }

        // Investigate (2): head to heard sound location along grid path
        if (stateIndex == 2 && !hasArrivedNew)
        {
            FollowActivePath();

            if (Vector3.Distance(transform.position, soundCenter) < 2f || !hasActivePath)
            {
                StopMovement();
                hasArrivedNew = true;
                timer = 0f;
                searchesCompleted = 0;
                hasSearchTarget = false;

                sm.ChangeState(new SearchState(this));
                stateIndex = 3;
                Debug.Log("Entering Search State");

                PickNextSearchPoint();
            }
        }

        // Search (3): check around the sound spot, then return
        if (stateIndex == 3)
        {
            timer += Time.deltaTime;
            FollowActivePath();

            if (hasSearchTarget && Vector3.Distance(transform.position, searchTarget) <= arriveThreshold)
            {
                searchesCompleted++;
                hasSearchTarget = false;

                if (searchesCompleted < searchChecks)
                {
                    PickNextSearchPoint();
                }
            }

            if (searchesCompleted >= searchChecks || timer >= searchWaitTime + (searchChecks * 1.5f))
            {
                StopMovement();
                timer = 0f;
                hasArrivedOld = false;

                sm.ChangeState(new ReturningState(this));
                stateIndex = 4;
                Debug.Log("Entering Returning State");

                StartPathTo(previousPosition, returnSpeed);
            }
        }

        // Returning (4): walk back to previous position, then resume Idle
        if (stateIndex == 4 && !hasArrivedOld)
        {
            FollowActivePath();

            if (Vector3.Distance(transform.position, previousPosition) < 2f || !hasActivePath)
            {
                StopMovement();
                hasArrivedOld = true;
                timer = 0f;

                sm.ChangeState(new IdleState(this));
                stateIndex = 0;
                Debug.Log("Entering Idle State");
            }
        }
    }

    private void PickNextRoamPoint()
    {
        if (grid == null || pathfinding == null) return;

        if (grid.TryGetRandomWalkablePoint(transform.position, roamRadius, out Vector3 point))
        {
            StartPathTo(point, roamSpeed);
        }
        else
        {
            StopMovement();
        }
    }

    private void PickNextSearchPoint()
    {
        if (grid == null || pathfinding == null) return;

        if (grid.TryGetRandomWalkablePoint(soundCenter, searchRadius, out Vector3 point))
        {
            searchTarget = point;
            hasSearchTarget = true;
            StartPathTo(point, searchSpeed);
        }
        else
        {
            hasSearchTarget = false;
            StopMovement();
        }
    }

    private void StartPathTo(Vector3 destination, float speed)
    {
        if (pathfinding == null) return;

        List<Node> candidatePath = pathfinding.FindPath(transform.position, destination);
        if (candidatePath != null && candidatePath.Count > 0)
        {
            activePath = candidatePath;
            pathIndex = 0;
            currentSpeed = speed;
            hasActivePath = true;
        }
        else
        {
            StopMovement();
        }
    }

    private void FollowActivePath()
    {
        if (!hasActivePath || activePath == null || pathIndex >= activePath.Count)
            return;

        Vector3 goal = activePath[pathIndex].worldPos;
        goal.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            goal,
            currentSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, goal) <= arriveThreshold)
        {
            pathIndex++;
            if (pathIndex >= activePath.Count)
            {
                hasActivePath = false;
            }
        }
    }

    private void StopMovement()
    {
        activePath = null;
        pathIndex = 0;
        currentSpeed = 0f;
        hasActivePath = false;
    }

    public void OnSoundHeard(Vector3 soundPosition)
    {
        heardSound = true;
        if (hearingComp != null)
        {
            hearingComp.lastHeardPosition = soundPosition;
        }
        soundCenter = soundPosition;

        if (stateIndex == 0 || stateIndex == 3)
        {
            previousPosition = transform.position;
            hasSearchTarget = false;
            timer = 0f;

            StopMovement();

            sm.ChangeState(new AlertedState(this));
            stateIndex = 1;
            Debug.Log("Entering Alerted State");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerGoapAgent agent))
            agent.FailRun("Collided with blind guard");
    }
}