using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseZone : MonoBehaviour
{
    public Transform player;     // assign your Player in Inspector
    public float fallThreshold = -2.0f; // how far below the island counts as "falling"

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null && player.position.y < fallThreshold)
        {
            Debug.Log("Game Over! Player fell off.");
            // Example: reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

            // OR disable player controls / show a UI panel:
            // player.gameObject.SetActive(false);
            // ShowGameOverScreen();
        }
    }
}
