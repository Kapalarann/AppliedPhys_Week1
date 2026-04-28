using UnityEngine;

public class gravityBasedFalling : MonoBehaviour
{
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        rb.AddForce(Vector3.down * 9.81f, ForceMode.Acceleration);
    }
}
