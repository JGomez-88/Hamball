using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    public GameObject[] powerupPrefabs;
    public Collider islandCollider;
    public float spawnInterval = 10f;
    public int maxPowerups = 3;

    private float timer = 0f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawnPowerup();
        }
    }

    private void TrySpawnPowerup()
    {
        int current = GameObject.FindGameObjectsWithTag("Powerup").Length;

        if(current >= maxPowerups)
        {
            return;
        }

        GameObject selectedPowerup = powerupPrefabs[Random.Range(0, powerupPrefabs.Length)];
        Vector3 spawnPosition = GetRandomPointInIsland();

        GameObject Powerup = Instantiate(selectedPowerup, spawnPosition, Quaternion.identity);

        Destroy(Powerup, 7f);
    }

    private Vector3 GetRandomPointInIsland()
    {
        Bounds b = islandCollider.bounds;

        float halfX = b.max.x * 0.5f;
        float halfZ = b.max.z * 0.5f;

        float x = Random.Range(-halfX, halfX) + 0f;
        float z = Random.Range(-halfZ, halfZ) + 0f;
        float y = b.max.y + 0.5f;

        return new Vector3(x, y, z);
    }
}
