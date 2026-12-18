using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveStep = 1f;
    public float jumpForce = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = gameObject.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    public void Move(int direction)
    {
        transform.Translate(Vector3.right * direction * moveStep);
    }

    public void Jump()
    {
        if (Mathf.Abs(rb.velocity.y) < 0.05f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
