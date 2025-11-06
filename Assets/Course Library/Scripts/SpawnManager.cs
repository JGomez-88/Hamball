using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemiesPerWave = 2;
    public float spawnRange = 8.5f;
    public int additionalEnemiesPerWave = 2;
    public const int MAX_WAVES = 2;
    
    [SerializeField] private int wave = 0;
    private GameObject LevelManager;
    private bool gameEnded = false;

    //void Start() => 

    //public GameObject enemyPrefab;
    //private float spawnRange = 8;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        SpawnWave();
        LevelManager = GameObject.FindWithTag("LevelManager");
        gameEnded = false;
    }

    void SpawnWave()
    {
        wave++;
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
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0 && !gameEnded)
        {
            gameEnded = true;

            if (wave >= MAX_WAVES)
            {
                LevelManager.GetComponent<LevelManager>().LevelComplete();
                enabled = false;
            }
            else
            {
                enemiesPerWave += additionalEnemiesPerWave; // optional difficulty ramp
                SpawnWave();
            }
        }
    }
}
