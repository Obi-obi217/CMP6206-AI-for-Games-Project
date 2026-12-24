using UnityEngine;

public class FaceMoveDirection : MonoBehaviour
{
    public float turnSpeed = 12f;
    Vector3 lastPos;

    void Start() => lastPos = transform.position;

    void Update()
    {
        Vector3 dir = transform.position - lastPos;
        dir.y = 0f;
        lastPos = transform.position;

        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
    }
}