using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class JumpingProjectiles : MonoBehaviour
{
    public float jumpForce = 6f;
    public bool isGrounded;
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if ( collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
