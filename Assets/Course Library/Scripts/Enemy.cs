
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Motion")]
    public float seekAccel = 6f;
    public float maxSpeed = 6f;
    public float arriveSlowdownRadius = 2f;

    [Header("Pursuit")]
    public float leadTimeMin = 0.05f;
    public float leadTimeMax = 0.6f;
    public float leadVelWeight = 1.0f;

    [Header("Tuning")]
    public float dampingGain = 0.5f;
    public float turnRate = 12f;

    [Header("Collision")]
    public float knockbackImpulse = 0.3f;

    [Header("Player motion detection")]
    [SerializeField] float stillSpeedThreshold = 0.05f; // m/s considered "not moving"

    Transform playerTf;
    Rigidbody playerRb;
    Rigidbody enemyRb;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        var player = GameObject.Find("Player");
        if (player)
        {
            playerTf = player.transform;
            playerRb = player.GetComponent<Rigidbody>();
        }
    }

    bool IsPlayerMoving()
    {
        if (!playerRb) return false;
        return playerRb.linearVelocity.sqrMagnitude > stillSpeedThreshold * stillSpeedThreshold;
    }

    void FixedUpdate()
    {
        if (transform.position.y < -.9f)
        {
            Destroy(gameObject);
        }

        if (!playerTf) return;

        // 1) Read player's velocity first
        Vector3 playerVel = (playerRb && IsPlayerMoving()) ? playerRb.linearVelocity : Vector3.zero;

        // 2) Predict only if moving; otherwise prediction contributes 0
        Vector3 toPlayer = playerTf.position - transform.position;
        float dist = toPlayer.magnitude;
        float leadTime = Mathf.Clamp(dist / Mathf.Max(maxSpeed, 0.01f), leadTimeMin, leadTimeMax);
        Vector3 predictedPos = playerTf.position + playerVel * leadTime * leadVelWeight;

        // 3) Seek/arrive toward predicted (or current) position
        Vector3 toPredicted = predictedPos - transform.position;
        float d = toPredicted.magnitude;

        float desiredSpeed = (d < arriveSlowdownRadius)
            ? Mathf.Lerp(0f, maxSpeed, d / Mathf.Max(arriveSlowdownRadius, 0.0001f))
            : maxSpeed;

        Vector3 desiredVel = (d > 0.001f) ? (toPredicted / d) * desiredSpeed : Vector3.zero;

        // Steering = desired - current (kills sideways drift)
        Vector3 steering = (desiredVel - enemyRb.linearVelocity) * seekAccel - enemyRb.linearVelocity * dampingGain;
        // Prevent upward acceleration (keeps movement on XZ plane)
        steering.y = 0f;
        if (enemyRb.linearVelocity.y > 0f)
            enemyRb.AddForce(Vector3.down * enemyRb.linearVelocity.y * 2f, ForceMode.Acceleration);

        enemyRb.AddForce(steering, ForceMode.Acceleration);
        // Clamp max speed (XZ only)
        Vector3 flatVel = enemyRb.linearVelocity;
        flatVel.y = 0f;
        if (flatVel.sqrMagnitude > maxSpeed * maxSpeed)
        {
            flatVel = flatVel.normalized * maxSpeed;
            enemyRb.linearVelocity = new Vector3(flatVel.x, enemyRb.linearVelocity.y, flatVel.z);
        }

        // Clamp max speed
        // if (enemyRb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        //     enemyRb.linearVelocity = enemyRb.linearVelocity.normalized * maxSpeed;

        // If you want spheres to roll naturally, don't set transform.rotation here.
    }

    void OnCollisionEnter(Collision c)
    {
        if (c.collider.CompareTag("Player"))
        {
            var hitRb = c.collider.attachedRigidbody;
            if (hitRb)
            {
                Vector3 dir = (hitRb.worldCenterOfMass - enemyRb.worldCenterOfMass).normalized;
                dir.y = 0f; // no upward knockback
                dir.Normalize();
                hitRb.AddForce(dir * knockbackImpulse, ForceMode.Impulse);
            }
        }
    }
}
