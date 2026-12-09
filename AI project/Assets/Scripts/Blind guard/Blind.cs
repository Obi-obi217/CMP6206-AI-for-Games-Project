using Unity.VisualScripting;
using UnityEngine;

public class Blind : MonoBehaviour
{
    private Hearing hearingComp;
    StateManager sm = new StateManager();
    int stateIndex = 0;
    public bool heardSound = false;
    float timer = 0f;
    Vector3 previousPosition;
    bool hasArrivedNew = false;
    bool hasArrivedOld = false;
    void Start()
    {
        sm.ChangeState(new IdleState(this));
        hearingComp = GetComponent<Hearing>();
    }

    // Update is called once per frame
    void Update()
    {
        sm.Update();

        if (hearingComp != null)
        {
            if ((Input.GetKeyDown(KeyCode.F) || stateIndex == 4) && hasArrivedOld)
            {
                hasArrivedOld = false;
                sm.ChangeState(new IdleState(this));
                stateIndex = 0;
                Debug.Log("Entering Idle State");
            }
            if ((Input.GetKeyDown(KeyCode.G) || heardSound) && (stateIndex == 0 || stateIndex == 2 || stateIndex == 4))
            {
                sm.ChangeState(new AlertedState(this));
                stateIndex = 1;
                Debug.Log("Entering Alerted State");
                previousPosition = transform.position;
                if (timer < 1f)
                {
                    timer += Time.deltaTime;
                    return;
                }
            }
            if (Input.GetKeyDown(KeyCode.H) || stateIndex == 1)
            {
                timer = 0f;
                heardSound = false;
                sm.ChangeState(new InvestigateState(this));
                stateIndex = 2;
                Debug.Log("Entering Investigate State");
                //transform.position = Vector3.MoveTowards(transform.position, hearingComp.lastHeardPosition, 1f * Time.deltaTime);

            }
            if ((Input.GetKeyDown(KeyCode.J) || stateIndex == 2) && hasArrivedNew)
            {
                hasArrivedNew = false;
                sm.ChangeState(new SearchState(this));
                stateIndex = 3;
                Debug.Log("Entering Search State");

            }
            if (Input.GetKeyDown(KeyCode.K) || stateIndex == 3)
            {
                if (timer < 2)
                {
                    timer += Time.deltaTime;
                    return;
                }
                sm.ChangeState(new ReturningState(this));
                stateIndex = 4;
                Debug.Log("Entering Returning State");
                //transform.position = Vector3.MoveTowards(transform.position, previousPosition, 1f * Time.deltaTime);

            }

            if (stateIndex == 2 && !hasArrivedNew)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    hearingComp.lastHeardPosition,
                    1f * Time.deltaTime
                );
                if (Vector3.Distance(transform.position, hearingComp.lastHeardPosition) <= 2f) hasArrivedNew = true;
            }
            if (stateIndex == 4 && !hasArrivedOld)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    previousPosition,
                    1f * Time.deltaTime
                );

                if (transform.position == previousPosition) hasArrivedOld = true;
            }
        }
    }
}
