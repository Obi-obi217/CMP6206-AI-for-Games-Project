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

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.V))
        //{
        //    PlaySound(0.2f); // Quiet
        //}

        //if (Input.GetKeyDown(KeyCode.B))
        //{
        //    PlaySound(0.4f); // Medium
        //}

        //if (Input.GetKeyDown(KeyCode.N))
        //{
        //    PlaySound(0.8f); // Loud
        //}
    }
}
