using UnityEngine;

public class Enemy : MonoBehaviour
{

    Vector3 InterceptPoint(Vector3 targetPos, Vector3 targetVel, float pursuerSpeed)
    {
        Vector3 dir = targetPos - transform.position;
        float t = dir.magnitude / Mathf.Max(pursuerSpeed, 0.15f);
        return targetPos + targetVel * t;
    }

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


        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        Vector3 interceptPoint;

        if (playerRb != null)
        {
            interceptPoint = InterceptPoint(player.transform.position, playerRb.linearVelocity, speed);
        }
        else
        {
            interceptPoint = player.transform.position;
        }

        Vector3 enemyDirection = (interceptPoint - transform.position).normalized;
        enemyRb.AddForce(enemyDirection * speed);

//Vector3 enemyDirection = (player.transform.position - transform.position).normalized;
 //enemyRb.AddForce(enemyDirection * speed);
    }
}