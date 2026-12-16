using Unity.VisualScripting;
using UnityEngine;

public class Blind : MonoBehaviour
{
    public PlayerPathfinding pathfinding;
    public Grid grid;

    public float roamRadius = 12f;
    public float roamSpeed = 3f;
    public float alertPauseTime = 0.75f;
    public float investigateSpeed = 6f;
    public float searchRadius = 4f;
    public float searchSpeed = 3.5f;
    public int searchChecks = 2;
    public float returnSpeed = 4f;
    public float arriveThreshold = 1.5f;
    public float searchWaitTime = 2f;

    private Hearing hearingComp;
    private StateManager sm = new StateManager();
    int stateIndex = 0;
    public bool heardSound = false;
    float timer = 0f;
    Vector3 previousPosition;
    Vector3 soundCenter;
    bool hasArrivedNew = false;
    bool hasArrivedOld = false;

    private Transform navTarget;
    private Vector3 roamTarget;
    private bool hasRoamTarget = false;
    private Vector3 searchTarget;
    private bool hasSearchTarget = false;
    private int searchesCompleted = 0;

    void Awake()
    {
        if (pathfinding == null) pathfinding = GetComponent<PlayerPathfinding>();
        if (grid == null) grid = FindAnyObjectByType<Grid>();

        navTarget = new GameObject($"{name}_NavTarget").transform;
        if (pathfinding != null) pathfinding.target = navTarget;
    }

    void Start()
    {
        hearingComp = GetComponent<Hearing>();
        sm.ChangeState(new IdleState(this));
        stateIndex = 0;
        Debug.Log("Entering Idle State");
    }

    void OnDestroy()
    {
        if (navTarget != null) Destroy(navTarget.gameObject);
    }

    void Update()
    {
        sm.Update();
        if (pathfinding == null) return;

        // Idle (0): random roaming on walkable grid cells when no sound is heard
        if (stateIndex == 0 && !heardSound)
        {
            if (!hasRoamTarget || Vector3.Distance(transform.position, roamTarget) <= arriveThreshold)
            {
                if (grid != null && grid.TryGetRandomWalkablePoint(transform.position, roamRadius, out Vector3 point))
                {
                    point.y = transform.position.y;
                    roamTarget = point;
                    hasRoamTarget = true;
                    MoveTo(roamTarget, roamSpeed);
                }
            }
        }

        // Alerted (1): brief stop before moving to investigate sound
        if (stateIndex == 1)
        {
            StopMovement();
            timer += Time.deltaTime;
            if (timer >= alertPauseTime && hearingComp != null)
            {
                timer = 0f;
                heardSound = false;
                hasArrivedNew = false;
                soundCenter = hearingComp.lastHeardPosition;
                sm.ChangeState(new InvestigateState(this));
                stateIndex = 2;
                Debug.Log("Entering Investigate State");
                MoveTo(soundCenter, investigateSpeed);
            }
        }

        // Investigate (2): head to heard sound location
        if (stateIndex == 2 && !hasArrivedNew)
        {
            if (Vector3.Distance(transform.position, soundCenter) < 2f)
            {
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

        // Search (3): check a smaller area around the sound spot, then return
        if (stateIndex == 3)
        {
            timer += Time.deltaTime;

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
                timer = 0f;
                hasArrivedOld = false;
                sm.ChangeState(new ReturningState(this));
                stateIndex = 4;
                Debug.Log("Entering Returning State");
                MoveTo(previousPosition, returnSpeed);
            }
        }

        // Returning (4): walk back to previous position, then resume Idle roaming
        if (stateIndex == 4 && !hasArrivedOld)
        {
            if (Vector3.Distance(transform.position, previousPosition) < 2f)
            {
                hasArrivedOld = true;
                hasRoamTarget = false;
                timer = 0f;
                sm.ChangeState(new IdleState(this));
                stateIndex = 0;
                Debug.Log("Entering Idle State");
            }
        }
    }

    public void OnSoundHeard(Vector3 soundPosition)
    {
        heardSound = true;
        if (hearingComp != null) hearingComp.lastHeardPosition = soundPosition;
        soundCenter = soundPosition;

        if (stateIndex == 0 || stateIndex == 3)
        {
            previousPosition = transform.position;
            hasRoamTarget = false;
            hasSearchTarget = false;
            timer = 0f;
            StopMovement();
            sm.ChangeState(new AlertedState(this));
            stateIndex = 1;
            Debug.Log("Entering Alerted State");
        }
    }

    private void PickNextSearchPoint()
    {
        if (grid != null && grid.TryGetRandomWalkablePoint(soundCenter, searchRadius, out Vector3 point))
        {
            point.y = transform.position.y;
            searchTarget = point;
            hasSearchTarget = true;
            MoveTo(searchTarget, searchSpeed);
        }
    }

    private void StopMovement()
    {
        if (pathfinding == null) return;
        pathfinding.moveSpeed = 0f;
        pathfinding.target = null;
    }

    private void MoveTo(Vector3 destination, float speed)
    {
        pathfinding.moveSpeed = speed;
        navTarget.position = destination;
        pathfinding.target = navTarget;
        pathfinding.RequestPath(destination);
    }
}