using UnityEngine;

public class Hearing : MonoBehaviour
{
    private float hearingRange = 4f;
    //public float hearingSensitivity = 1f;
    private Blind blindComp;

    public Vector3 lastHeardPosition;
    //public bool heardSound = false;

    void Start()
    {
        blindComp = GetComponent<Blind>();
        Debug.Log(blindComp);
    }
    public void HearSound(Vector3 soundPosition, float soundRange)
    {

        float distance = Vector3.Distance(transform.position, soundPosition);

        if ((soundRange + hearingRange) >= distance)
        {
            lastHeardPosition = soundPosition;
            blindComp.heardSound = true;
            Debug.Log($"{gameObject.name} heard a sound at {soundPosition}");
        }
        else
        {
            Debug.Log($"{gameObject.name} did not hear the sound at {soundPosition}");
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(transform.position, hearingRange);
    }
}