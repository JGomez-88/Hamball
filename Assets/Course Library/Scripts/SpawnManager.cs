using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject enemy2Prefab;
    public int enemiesPerWave = 2;
    public float spawnRange = 8.5f;
    private int wave = 0;

    //void Start() => 

    //public GameObject enemyPrefab;
    //private float spawnRange = 8;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        SpawnWave();
    }

    void SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
    }
    private Vector3 GenerateSpawnPosition()
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPosition = new Vector3(spawnPosX,0,spawnPosZ);
        return randomPosition;
    }
    // Update is called once per frame
    void Update()
    {
         // when all enemies are gone, start next wave
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            wave++;
            enemiesPerWave += 2; // optional difficulty ramp
            SpawnWave();
        }
    }
}
