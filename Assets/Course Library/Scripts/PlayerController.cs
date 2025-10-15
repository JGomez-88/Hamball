


using UnityEngine;


public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float rollSpeed = 4.0f; // Adjust this value in the Inspector for desired speed
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Rigidbody component of the ball
    }
    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        if (transform.position.y < -4f)
        {
            Destroy(gameObject);
        }

        Vector3 moveDirection = new Vector3(moveHorizontal, 0f, moveVertical).normalized;

        // Use force but clear old velocity to avoid buildup
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, moveDirection * rollSpeed, 0.2f);
    }
   
}
