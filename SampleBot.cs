using UnityEngine;

public class SampleBot : MonoBehaviour //3D
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float stoppingDistance = 2.0f;
    [SerializeField] private float turnSpeed = 10f;

    private void Update()
    {
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f; // movement on the XZ plane

        float distance = toTarget.magnitude;
        if (distance <= stoppingDistance) return;

        Vector3 direction = toTarget / distance;

        // Rotate towards the player
        Quaternion desiredRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, turnSpeed * Time.deltaTime);

        // Move towards the player
        transform.position += direction * (moveSpeed * Time.deltaTime);
    }
}
