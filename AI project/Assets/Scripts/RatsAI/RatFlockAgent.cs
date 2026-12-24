using System.Collections.Generic;
using UnityEngine;

public class RatFlockAgent : MonoBehaviour
{
    public static readonly List<RatFlockAgent> AllRats = new List<RatFlockAgent>();

    public Grid grid;
    public PlayerSound soundSource;

    public float moveSpeed = 4.5f;
    public float neighborRadius = 2.5f;
    public float separationWeight = 2.2f;
    public float targetWeight = 1.2f;
    public float retargetInterval = 3f;
    public float noiseRange = 1.5f;

    // Sound only emits while moving/fleeing
    public float noiseInterval = 1f;
    private float noiseTimer;

    [Header("Flee")]
    public LayerMask threatLayers;
    public float fleeRadius = 6f;
    public float fleeWeight = 3.5f;

    Vector3 currentTarget;
    float retargetTimer;

    void OnEnable()
    {
        AllRats.Add(this);
        if (grid == null) grid = FindFirstObjectByType<Grid>();
        if (soundSource == null) soundSource = FindFirstObjectByType<PlayerSound>();
        PickNewTarget();
    }

    void OnDisable() => AllRats.Remove(this);

    void Update()
    {
        retargetTimer -= Time.deltaTime;
        if (retargetTimer <= 0f || Vector3.Distance(transform.position, currentTarget) < 0.6f)
            PickNewTarget();

        Vector3 toTarget = currentTarget - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude > 0.001f) toTarget.Normalize();

        Vector3 separation = ComputeSeparation();
        Vector3 flee = ComputeFlee();
        Vector3 dir = toTarget * targetWeight + separation * separationWeight + flee * fleeWeight;
        dir.y = 0f;

        bool isMoving = false;
        if (dir.sqrMagnitude > 0.001f)
        {
            isMoving = true;
            dir.Normalize();
            transform.position += dir * moveSpeed * Time.deltaTime;
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 12f * Time.deltaTime);
        }

        if (isMoving)
        {
            noiseTimer -= Time.deltaTime;
            if (noiseTimer <= 0f)
            {
                noiseTimer = noiseInterval;
                if (soundSource != null)
                    soundSource.PlaySound(transform.position, noiseRange);
            }
        }
    }

    Vector3 ComputeSeparation()
    {
        Vector3 push = Vector3.zero;
        float sqrRadius = neighborRadius * neighborRadius;

        for (int i = 0; i < AllRats.Count; i++)
        {
            RatFlockAgent other = AllRats[i];
            if (other == this) continue;

            Vector3 offset = transform.position - other.transform.position;
            offset.y = 0f;
            float dSq = offset.sqrMagnitude;

            if (dSq > 0.0001f && dSq < sqrRadius)
                push += offset.normalized / Mathf.Sqrt(dSq);
        }

        return push;
    }

    Vector3 ComputeFlee()
    {
        Vector3 push = Vector3.zero;
        float sqrRadius = fleeRadius * fleeRadius;

        Collider[] hits = Physics.OverlapSphere(transform.position, fleeRadius, threatLayers);
        for (int i = 0; i < hits.Length; i++)
        {
            Vector3 offset = transform.position - hits[i].transform.position;
            offset.y = 0f;
            float dSq = offset.sqrMagnitude;

            if (dSq > 0.0001f && dSq < sqrRadius)
                push += offset.normalized / Mathf.Sqrt(dSq);
        }

        return push;
    }

    void PickNewTarget()
    {
        retargetTimer = retargetInterval;
        if (grid != null && grid.TryGetRandomWalkablePoint(transform.position, 8f, out Vector3 spot))
            currentTarget = spot;
        else
            currentTarget = transform.position;
    }

    private void OnDrawGizmos()
    {
        if (noiseRange <= 0f) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, noiseRange);
    }
}