using UnityEngine;

public class FollowObject : MonoBehaviour
{
    [SerializeField] Transform objectToFollow;

    Vector3 basePos;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        basePos = transform.position - objectToFollow.position;
    }

    void FixedUpdate()
    {
        Vector3 rotatedOffset = objectToFollow.TransformDirection(basePos);
        rb.MovePosition(objectToFollow.position + rotatedOffset);
        rb.MoveRotation(objectToFollow.eulerAngles.z);
    }
}
