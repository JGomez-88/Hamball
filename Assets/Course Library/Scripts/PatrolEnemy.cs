using UnityEngine;
using System.Collections.Generic;

public class Patroller : MonoBehaviour
{
    [Header("Patrol Settings")]
    public int patrolPointCount = 4;
    public float patrolRadius = 5f;
    public float patrolSpeed = 3f;
    public float waitTimeAtPoint = 1f;

    [Header("Chase Settings")]
    public Transform player;
    public float chaseSpeed = 6f;
    public float detectionRadius = 8f;

    private List<Vector3> patrolPoints = new List<Vector3>();
    private int currentPoint = 0;
    private float waitTimer = 0f;
    private Rigidbody rb;

    private enum State { Patrol, Chase }
    private State currentState = State.Patrol;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Generate patrol points relative to spawn
        Vector3 spawnPos = transform.position;
        patrolPoints.Clear();
        for (int i = 0; i < patrolPointCount; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-patrolRadius, patrolRadius),
                0f,
                Random.Range(-patrolRadius, patrolRadius)
            );
            patrolPoints.Add(spawnPos + offset);
        }

        // Find player if not assigned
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

        // Switch states
        if (currentState == State.Patrol && distToPlayer < detectionRadius)
            currentState = State.Chase;
        else if (currentState == State.Chase && distToPlayer > detectionRadius * 1.5f)
            currentState = State.Patrol;

        // Behavior
        if (currentState == State.Patrol) Patrol();
        else if (currentState == State.Chase) Chase();
    }

    void Patrol()
    {
        Vector3 target = patrolPoints[currentPoint];
        Vector3 dir = target - transform.position;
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
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        Vector3 move = dir.normalized * chaseSpeed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        RotateTowards(move);
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 0.1f);
        }
    }
}
