using UnityEngine;

public class Hearing : MonoBehaviour
{
    public float hearingRange = 7f;
    private Blind blindComp;

    public Vector3 lastHeardPosition;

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

            if (blindComp != null)
            {
                blindComp.OnSoundHeard(soundPosition);
            }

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