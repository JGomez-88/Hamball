using UnityEngine;

public class Blocker : MonoBehaviour
{
    [Header("Motion")]
    public float seekAccel = 6f;
    public float maxSpeed = 6f;
    public float arriveSlowdownRadius = 2f;

    [Header("Pursuit / Intercept")]
    public float leadTimeMin = 0.05f;
    public float leadTimeMax = 0.8f;
    public float leadVelWeight = 1.2f;   // >1 means predict further ahead
    public float blockAheadFactor = 1.5f; // how far ahead of player to aim

    [Header("Tuning")]
    public float dampingGain = 0.5f;
    public float turnRate = 12f;

    [Header("Collision")]
    public float knockbackImpulse = 0.3f;

    private Transform playerTf;
    private Rigidbody playerRb;
    private Rigidbody enemyRb;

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

    void FixedUpdate()
    {
        if (!playerTf || !enemyRb) return;

        // --- Despawn if fallen ---
        if (transform.position.y < -3f)
        {
            Destroy(gameObject);
            return;
        }

        // --- Player kinematics ---
        Vector3 playerPos = playerTf.position;
        Vector3 playerVel = playerRb ? playerRb.linearVelocity : Vector3.zero;

        // --- Vector from enemy to player ---
        Vector3 toPlayer = playerPos - transform.position;
        float dist = toPlayer.magnitude;

        // --- Predictive lead time ---
        float leadTime = Mathf.Clamp(dist / Mathf.Max(maxSpeed, 0.01f), leadTimeMin, leadTimeMax);

        // --- Intercept prediction: go AHEAD of player’s movement ---
        Vector3 predictedPos = playerPos + playerVel * leadTime * leadVelWeight;
        Vector3 blockPos = predictedPos + playerVel.normalized * blockAheadFactor; // move slightly ahead to cut off

        // --- Desired movement direction ---
        Vector3 toTarget = blockPos - transform.position;
        float d = toTarget.magnitude;

        // --- Smooth arrival slowdown ---
        float desiredSpeed = (d < arriveSlowdownRadius)
            ? Mathf.Lerp(0f, maxSpeed, d / Mathf.Max(arriveSlowdownRadius, 0.0001f))
            : maxSpeed;

        Vector3 desiredVel = (d > 0.001f) ? (toTarget / d) * desiredSpeed : Vector3.zero;

        // --- PD control for steering ---
        Vector3 curVel = enemyRb.linearVelocity;
        Vector3 accelCmd = (desiredVel - curVel) * seekAccel - curVel * dampingGain;
        enemyRb.AddForce(accelCmd, ForceMode.Acceleration);

        // --- Rotate toward movement direction ---
        Vector3 flatVel = new Vector3(enemyRb.linearVelocity.x, 0, enemyRb.linearVelocity.z);
        if (flatVel.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatVel.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnRate * Time.fixedDeltaTime);
        }

        // --- Clamp top speed ---
        if (flatVel.sqrMagnitude > maxSpeed * maxSpeed)
        {
            flatVel = flatVel.normalized * maxSpeed;
            enemyRb.linearVelocity = new Vector3(flatVel.x, enemyRb.linearVelocity.y, flatVel.z);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.collider.attachedRigidbody;
            if (playerRb)
            {
                Vector3 dir = (playerRb.worldCenterOfMass - enemyRb.worldCenterOfMass).normalized;
                dir.y = 0f;
                playerRb.AddForce(dir * knockbackImpulse, ForceMode.Impulse);
            }
        }
    }

#if UNITY_EDITOR
    // Draw debug lines so you can see where it's predicting
    void OnDrawGizmos()
    {
        if (!playerTf) return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, playerTf.position);

        if (playerRb)
        {
            Vector3 future = playerTf.position + playerRb.linearVelocity * 1.5f;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(playerTf.position, future);
        }
    }
#endif
}
