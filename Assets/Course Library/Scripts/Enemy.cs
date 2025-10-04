using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 4.0f;
    private Rigidbody enemyRb;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 enemyDirection = (player.transform.position - transform.position).normalized;
        enemyRb.AddForce(enemyDirection * speed);
    }
}