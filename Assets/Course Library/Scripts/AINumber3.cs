using UnityEngine;
using System.Collections;

public class Enemy3 : MonoBehaviour
{
    // Motion Variables
    public float seekAccel = 6f;           // How hard the enemy accelerates toward the player
    public float maxSpeed = 6f;            // Clamp so it doesn't jitter
    public float arriveSlowdownRadius = 2f; // Start easing when this close

    // Pursuit Variables
    public float leadTimeMin = 0.05f;        // Small prediction helps a lot
    public float leadTimeMax = 0.6f;         // Don't over-lead
    public float leadVelWeight = 1.0f;       // How much of player's velocity to trust

    // Tuning Variables
    public float dampingGain = 0.5f;         // PD damping vs current velocity (0..1)
    public float turnRate = 12f;             // How quickly to face movement direction

    // Collision Handling
    public float knockbackImpulse = 0.3f;    // Knockback force
    public float evadeChance = 0.1f;         // Chance to randomly evade

    // AI Health (for avoiding damage, if implemented)
    public float health = 100f;
    public float damageAvoidanceRadius = 3f; // Avoid being near the player when damage is imminent

    private Transform playerTf;
    private Rigidbody playerRb;
    private Rigidbody enemyRb;
    private GameObject player;
    private bool isRecoveringFromKnockback = false;

    // For recovery time after knockback
    private float lastKnockbackTime = 0f;
    private float knockbackCooldown = 1.5f; // Time before AI can act after knockback

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");

        // Assign playerTf and playerRb
        if (player != null)
        {
            playerTf = player.transform;
            playerRb = player.GetComponent<Rigidbody>();
        }
    }

    void FixedUpdate()
    {
        if (!player || isRecoveringFromKnockback) return;  // Do nothing if recovering from knockback

        // Destroy enemy if it falls too far below
        if (transform.position.y < -3f)
        {
            Destroy(gameObject);
        }

        // Calculate distance to player
        Vector3 toPlayer = playerTf.position - transform.position;
        float dist = toPlayer.magnitude;

        // Lead time for prediction
        float leadTime = Mathf.Clamp(dist / Mathf.Max(maxSpeed, 0.01f), leadTimeMin, leadTimeMax);
        Vector3 playerVel = playerRb ? playerRb.linearVelocity : Vector3.zero;

        // Predict player position
        Vector3 predictedPos = playerTf.position + playerVel * leadTime * leadVelWeight;
        Vector3 toPredicted = predictedPos - transform.position;
        float d = toPredicted.magnitude;

        // Random chance for evasive behavior (10% chance to evade)
        if (Random.Range(0f, 1f) < evadeChance)
        {
            EvadePlayer();
            return;
        }

        // Check if the AI should avoid damage (by keeping distance from the player)
        if (dist < damageAvoidanceRadius)
        {
            // Try to move away from the player
            MoveAwayFromPlayer();
            return;
        }

        // Predict desired direction and movement
        Vector3 desiredDir = (d > 0.001f) ? toPredicted / d : Vector3.zero;

        // Smooth turning towards the predicted direction
        if (desiredDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredDir);
            enemyRb.rotation = Quaternion.Slerp(enemyRb.rotation, targetRotation, Time.deltaTime * turnRate);
        }

        // Accelerate towards the player
        enemyRb.AddForce(desiredDir * seekAccel, ForceMode.Acceleration);

        // Clamp max speed to avoid jitter
        if (enemyRb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            enemyRb.linearVelocity = enemyRb.linearVelocity.normalized * maxSpeed;
        }

        // Slowdown as the AI gets closer
        if (d < arriveSlowdownRadius)
        {
            float desiredSpeed = Mathf.Lerp(0f, maxSpeed, d / Mathf.Max(arriveSlowdownRadius, 0.0001f));
            enemyRb.linearVelocity = Vector3.ClampMagnitude(enemyRb.linearVelocity, desiredSpeed);
        }
    }

    void EvadePlayer()
    {
        // Randomly move in a different direction to avoid the player
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        enemyRb.AddForce(randomDir * seekAccel, ForceMode.Acceleration);
    }

    void MoveAwayFromPlayer()
    {
        // Move away from the player (escape behavior)
        Vector3 moveAwayDir = (transform.position - playerTf.position).normalized;
        enemyRb.AddForce(moveAwayDir * seekAccel, ForceMode.Acceleration);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player") && !isRecoveringFromKnockback)
        {
            Rigidbody playerRb = collision.collider.attachedRigidbody;
            if (playerRb != null)
            {
                // Direction from enemy to player at impact time
                Vector3 dir = (playerRb.worldCenterOfMass - enemyRb.worldCenterOfMass).normalized;

                // Apply knockback
                enemyRb.AddForce(dir * knockbackImpulse, ForceMode.Impulse);

                // Start knockback recovery
                StartCoroutine(RecoverFromKnockback(knockbackCooldown));
            }
        }
    }

    private IEnumerator RecoverFromKnockback(float waitTime)
    {
        isRecoveringFromKnockback = true;
        lastKnockbackTime = Time.time;
        yield return new WaitForSeconds(waitTime);
        isRecoveringFromKnockback = false;
    }
}
