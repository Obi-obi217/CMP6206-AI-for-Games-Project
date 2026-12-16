using UnityEngine;

public class VisionSensor : MonoBehaviour
{
    public Transform targetToCheck; // Optional: assign blindGuard here for Scene view preview
    public float viewDistance = 12f;
    public float viewAngle = 90f;
    public float eyeHeight = 1.5f;
    public LayerMask obstacleMask = ~0; // Optional: filter walls/obstacles if needed

    public bool CanSee(Transform target)
    {
        if (target == null) return false;

        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = target.position + Vector3.up * 1.0f;
        Vector3 direction = targetPoint - eyes;
        float distance = direction.magnitude;

        if (distance > viewDistance)
            return false;

        if (Vector3.Angle(transform.forward, direction) > viewAngle * 0.5f)
            return false;

        if (Physics.Raycast(eyes, direction.normalized, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == target || hit.transform.IsChildOf(target))
                return true;

            // Blocked by a wall or obstacle
            return false;
        }

        return true;
    }

    private void OnDrawGizmos()
    {
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;

        // Player eye origin
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(eyes, 0.15f);

        // Left and right field-of-view edges
        Vector3 leftBoundary = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.white;
        Gizmos.DrawRay(eyes, leftBoundary * viewDistance);
        Gizmos.DrawRay(eyes, rightBoundary * viewDistance);

        // Preview line to assigned target (e.g., blindGuard)
        if (targetToCheck != null)
        {
            bool canSee = Application.isPlaying && CanSee(targetToCheck);
            Gizmos.color = canSee ? Color.green : Color.yellow;
            Gizmos.DrawLine(eyes, targetToCheck.position + Vector3.up * 1.0f);
        }
    }
}