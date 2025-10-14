using UnityEngine;



public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private GameObject focalPoint;
    public float speed = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float rollSpeed = 10f; // Adjust this value in the Inspector for desired speed
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Rigidbody component of the ball
    }

    void FixedUpdate() // Use FixedUpdate for physics-related operations
    {
        // Get input for horizontal movement (left/right arrow keys or A/D)
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Combine input into a single vector
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Apply force to the Rigidbody to roll the ball
        rb.AddForce(movement * rollSpeed);
    }
}
