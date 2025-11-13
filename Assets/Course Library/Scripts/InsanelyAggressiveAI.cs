
using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    //Motion
    public float seekAccel = 6f;         // how hard the enemy accelerates toward the player
    public float maxSpeed = 6f;           // clamp so it doesn't jitter
    public float arriveSlowdownRadius = 2f;  // start easing when this close


    //Pursuit
    public float leadTimeMin = 0.05f;        // small prediction helps a lot
    public float leadTimeMax = 0.6f;         // don't over-lead
    public float leadVelWeight = 1.0f;       // how much of player's velocity to trust

    //Tuning   
    public float dampingGain = 0.5f;         // PD damping vs current velocity (0..1)
    public float turnRate = 12f;             // how quickly to face movement dir

    //Collision
    public float knockbackImpulse = 0.3f;

    private Transform playerTf;
    private Rigidbody playerRb;
    private Rigidbody enemyRb;
    private GameObject player;


    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");

        // Assign playerTf and playerRb here
        if (player != null) // Always check if player was found
        {
            playerTf = player.transform;
            playerRb = player.GetComponent<Rigidbody>();
        }

    }













    /*void FixedUpdate()
    {
        if (!player) return;

        if (transform.position.y < -3f)
        {
            Destroy(gameObject);
        }


        Vector3 playerVel = Vector3.zero;
        Vector3 toPlayer = (player.transform.position - transform.position);
        float dist = toPlayer.magnitude;
        float leadTime = Mathf.Clamp(dist / Mathf.Max(maxSpeed, 0.01f), leadTimeMin, leadTimeMax);
        Vector3 predictedPos = playerTf.position + playerVel * leadTime * leadVelWeight;
        Vector3 toPredicted = predictedPos - transform.position;
        float d = toPredicted.magnitude;


        Vector3 lookDirection = toPlayer.normalized;

        // Accelerate toward player
        enemyRb.AddForce(lookDirection * seekAccel, ForceMode.Acceleration);

        // Clamp max speed for stability
        if (enemyRb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            enemyRb.linearVelocity = enemyRb.linearVelocity.normalized * maxSpeed;
        }
        float desiredSpeed = maxSpeed;
        if (d < arriveSlowdownRadius)
        {
            // Ease speed as we get close to reduce orbiting/jitter
            desiredSpeed = Mathf.Lerp(0f, maxSpeed, d / Mathf.Max(arriveSlowdownRadius, 0.0001f));
        }
        // --- Predictive pursuit: estimate where the player will be ---


        if (playerRb) playerVel = playerRb.linearVelocity;

        // lead time scales with distance and our speed capability

        // --- Desired velocity with "arrive" slowdown near target ---


        Vector3 desiredDir = (d > 0.001f) ? toPredicted / d : Vector3.zero;

    }*/

    void FixedUpdate()
    {
        if (!playerTf || !enemyRb) return;

        // Safety: despawn if fallen
        if (transform.position.y < -3f)
        {
            Destroy(gameObject);
            return;
        }

        // --- Read player kinematics FIRST ---
        Vector3 playerVel = (playerRb != null) ? playerRb.linearVelocity : Vector3.zero;

        // --- Predictive pursuit target ---
        Vector3 toPlayer = playerTf.position - transform.position;
        float dist = toPlayer.magnitude;
        float leadTime = Mathf.Clamp(dist / Mathf.Max(maxSpeed, 0.01f), leadTimeMin, leadTimeMax);
        Vector3 predictedPos = playerTf.position + playerVel * leadTime * leadVelWeight;

        Vector3 toPred = predictedPos - transform.position;
        float d = toPred.magnitude;

        // --- Arrival: choose speed based on distance ---
        float desiredSpeed = (d < arriveSlowdownRadius)
            ? Mathf.Lerp(0f, maxSpeed, d / Mathf.Max(arriveSlowdownRadius, 0.0001f))
            : maxSpeed;

        Vector3 desiredDir = (d > 0.001f) ? (toPred / d) : Vector3.zero;
        Vector3 desiredVel = desiredDir * desiredSpeed;

        // --- PD steering toward desired velocity ---
        Vector3 curVel = enemyRb.linearVelocity;
        Vector3 velError = (desiredVel - curVel);          // P term
        Vector3 damping = curVel * dampingGain;            // D-like term (simple)
        Vector3 accelCmd = velError * seekAccel - damping; // Acceleration command

        accelCmd.y = Mathf.Min(accelCmd.y, 0f);

        enemyRb.AddForce(accelCmd, ForceMode.Acceleration);

        // --- Face movement direction (optional but looks smarter) ---
        Vector3 faceVel = enemyRb.linearVelocity;
        if (faceVel.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(faceVel.normalized, Vector3.up);
            // turnRate ~ "how fast to converge" per second
            float t = Mathf.Clamp01(turnRate * Time.fixedDeltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, t);
        }

        // --- Clamp top speed (correct API) ---
        if (enemyRb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            enemyRb.linearVelocity = enemyRb.linearVelocity.normalized * maxSpeed;
        }
    }




    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.collider.attachedRigidbody;
            if (playerRb != null)
            {
                // Direction from enemy to player at impact time
                Vector3 dir = (playerRb.worldCenterOfMass - enemyRb.worldCenterOfMass).normalized;

                // Clear a bit of player draggy velocity so impulse is crisp
                // (Optional) playerRb.velocity = Vector3.ProjectOnPlane(playerRb.velocity, Vector3.up);

                // Apply the one-time punt
                playerRb.AddForce(dir * knockbackImpulse, ForceMode.Impulse);
            }
        }
    }
}
