using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    void Awake()
    {
        gameObject.SetActive(false);          // hidden at start
        Time.timeScale = 1f;                  // normal speed on load
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Show()
    {
        Debug.Log("[GameOverScreen] Show()");
        gameObject.SetActive(true);           // should turn bold in Hierarchy
        Time.timeScale = 0f;                  // pause gameplay
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Add Menu and Quit button later
}
