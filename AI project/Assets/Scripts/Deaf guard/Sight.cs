using UnityEngine;

public class Sight : MonoBehaviour
{
    public Transform player;
    public float viewDistance = 10f;
    public float viewAngle = 90f;
    public Light spotLight; // Optional: assign guard's spotlight

    private PlayerGoapAgent playerAgent;
    private int guardId;

    void Start()
    {
        guardId = GetInstanceID();
        if (player != null)
            playerAgent = player.GetComponent<PlayerGoapAgent>();
    }

    void Update()
    {
        bool spotted = CanSeePlayer();

        if (spotLight != null)
            spotLight.enabled = spotted;

        if (playerAgent != null)
            playerAgent.SetLitByDeafGuard(guardId, spotted);
    }

    public bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyes = transform.position + Vector3.up * 1.5f;
        Vector3 direction = player.position - eyes;

        if (direction.magnitude > viewDistance)
            return false;

        if (Vector3.Angle(transform.forward, direction) > viewAngle / 2f)
            return false;

        if (Physics.Raycast(eyes, direction.normalized, out RaycastHit hit, direction.magnitude))
        {
            if (hit.transform == player || hit.transform.IsChildOf(player))
                return true;
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Vector3 eyes = transform.position + Vector3.up * 1.5f;

        // Eye point
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(eyes, 0.15f);

        // Left and right view cone edges
        Vector3 leftBoundary = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.white;
        Gizmos.DrawRay(eyes, leftBoundary * viewDistance);
        Gizmos.DrawRay(eyes, rightBoundary * viewDistance);

        // Line of sight check to player
        if (player != null)
        {
            bool spotted = Application.isPlaying && CanSeePlayer();
            Gizmos.color = spotted ? Color.green : Color.yellow;
            Gizmos.DrawLine(eyes, player.position);
        }
    }
}