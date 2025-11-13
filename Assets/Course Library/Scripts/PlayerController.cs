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

    private float lerpFactor = 0.4f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalRollSpeed = rollSpeed;
        originalMass = rb.mass;
    }

    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        if (transform.position.y < -.9f)
        {
            Destroy(gameObject);
            audioManager.Instance.StopMusic();
            audioManager.Instance.PlaySFX("GameOver");
        }

        Vector3 moveDirection = new Vector3(moveHorizontal, 0f, moveVertical).normalized;

        // Faster acceleration: increase the lerp factor
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, moveDirection * rollSpeed, 0.4f);
    }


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

    public void SetLerpFactor(float factor)
    {
        lerpFactor = factor;
    }

    public float GetOriginalRollSpeed()
    {
        return originalRollSpeed;
    }
    

}
