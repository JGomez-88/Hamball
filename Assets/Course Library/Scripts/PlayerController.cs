using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    public float rollSpeed = 5.0f;
    public bool hasPowerup;

    // You can tune these values in the Inspector
    public float speedMultiplier = 2.05f;
    public float massMultiplier = 1.5f;
    public float powerupDuration = 6f;

    private float originalRollSpeed;
    private float originalMass;
    private GameObject LevelManager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalRollSpeed = rollSpeed;
        originalMass = rb.mass;
        LevelManager = GameObject.FindWithTag("LevelManager");
    }

    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        if (transform.position.y < -.9f)
        {
            LevelManager.GetComponent<LevelManager>().GameOver();
            Destroy(gameObject);
        }

        Vector3 moveDirection = new Vector3(moveHorizontal, 0f, moveVertical).normalized;

        // Faster acceleration: increase the lerp factor
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, moveDirection * rollSpeed, 0.4f);
    }

    //Getters
    public float getOriginalSpeed()
    {
        return originalRollSpeed;
    }
    public float getOriginalMass()
    {
        return originalMass;
    }
    //This one isn't super necessary because of the GetComponent function but it's here for consistency
    public Rigidbody getRigidBody()
    {
        return rb;
    }

    /*
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
            rollSpeed *= speedMultiplier;
            rb.mass *= massMultiplier;
        }
    }

    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(powerupDuration);
        hasPowerup = false;
        rollSpeed = originalRollSpeed;
        rb.mass = originalMass;
    }
    */
}
