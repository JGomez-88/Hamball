using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public PowerupSpawner[] powerupSpawners;
    public float spawnInterval = 15f;
    [SerializeField] private float spawnTimer = 5f;
    private bool spawnerIsOn = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnerIsOn = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnerIsOn)
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
            }
            else
            {
                spawnTimer += spawnInterval;
                spawnPowerup();
            }
        }
    }

    private void spawnPowerup()
    {
        int num = Random.Range(0, powerupSpawners.Length);
        Debug.Log(num);
        powerupSpawners[num].spawn();
    }
}
