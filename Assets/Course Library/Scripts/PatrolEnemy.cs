using UnityEngine;
using System.Collections.Generic;

public class EnemyPatrolChase : MonoBehaviour
{
    [Header("Patrol Settings")]
    public List<Transform> patrolPoints;
    public float patrolSpeed = 3f;
    public float waitTimeAtPoint = 1.5f;

    [Header("Chase Settings")]
    public float chaseSpeed = 6f;
    public float detectionRadius = 8f;
    public float loseSightRadius = 12f;

    [Header("References")]
    public Transform player;

    private int currentPoint = 0;
    private float waitTimer = 0f;
    private Rigidbody rb;

    private enum State { Patrol, Chase }
    private State currentState = State.Patrol;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; // prevent spinning

        if (patrolPoints.Count == 0)
            Debug.LogWarning("No patrol points assigned to " + gameObject.name);

        if (!player)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj) player = playerObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (!player || patrolPoints.Count == 0) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // --- State transitions ---
        if (currentState == State.Patrol && distToPlayer < detectionRadius)
        {
            currentState = State.Chase;
        }
        else if (currentState == State.Chase && distToPlayer > loseSightRadius)
        {
            currentState = State.Patrol;
        }

        // --- State behavior ---
        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
        }
    }

    void Patrol()
    {
        Transform target = patrolPoints[currentPoint];
        Vector3 dir = (target.position - transform.position);
        dir.y = 0f;

        if (dir.magnitude < 0.3f)
        {
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitTimeAtPoint)
            {
                currentPoint = (currentPoint + 1) % patrolPoints.Count;
                waitTimer = 0f;
            }
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 move = dir.normalized * patrolSpeed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        RotateTowards(move);
    }

    void Chase()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        Vector3 move = toPlayer.normalized * chaseSpeed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        RotateTowards(move);
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 0.1f);
        }
    }

    // Optional debug view
#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseSightRadius);
    }
#endif
}
