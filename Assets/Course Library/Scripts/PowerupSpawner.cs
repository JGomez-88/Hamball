using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    public GameObject[] powerups;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawn()
    {
        GameObject newPowerup = powerups[Random.Range(0, powerups.Length)];
        Instantiate(newPowerup, transform.position, transform.rotation);
        
    }
}
