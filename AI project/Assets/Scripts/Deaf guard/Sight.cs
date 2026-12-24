using UnityEngine;

public class Sight : MonoBehaviour
{
    public LayerMask detectableLayers;
    public LayerMask obstacleMask;
    public float viewDistance = 7f;
    public float viewAngle = 90f;
    public Light spotLight;

    void Update()
    {
        bool spotted = CanSeeTarget();

        if (spotLight != null)
            spotLight.enabled = spotted;
    }

    public bool CanSeeTarget()
    {
        Vector3 eyes = transform.position + Vector3.up * 1.5f;
        Collider[] hits = Physics.OverlapSphere(eyes, viewDistance, detectableLayers);

        for (int i = 0; i < hits.Length; i++)
        {
            Transform target = hits[i].transform;
            if (target == transform || target.IsChildOf(transform))
                continue;

            Vector3 direction = target.position - eyes;
            if (direction.magnitude > viewDistance)
                continue;

            if (Vector3.Angle(transform.forward, direction) > viewAngle / 2f)
                continue;

            if (Physics.Linecast(eyes, target.position + Vector3.up * 1.0f, obstacleMask, QueryTriggerInteraction.Ignore))
                continue;

            return true;
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Vector3 eyes = transform.position + Vector3.up * 1.5f;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(eyes, 0.15f);

        Vector3 leftBoundary = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.white;
        Gizmos.DrawRay(eyes, leftBoundary * viewDistance);
        Gizmos.DrawRay(eyes, rightBoundary * viewDistance);
    }
}