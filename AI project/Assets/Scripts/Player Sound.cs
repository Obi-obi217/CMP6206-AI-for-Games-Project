using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    public void PlaySound(Vector3 soundPosition, float soundRange)
    {
        Hearing[] canHear = FindObjectsByType<Hearing>(FindObjectsSortMode.None);
        foreach (Hearing entity in canHear )
        {
            entity.HearSound(soundPosition, soundRange);
        }
    }
}
