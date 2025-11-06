
using UnityEngine;
using UnityEngine.SceneManagement;


public class EventManager : MonoBehaviour
{
    public GameObject targetObject;
    [SerializeField] private GameObject pauseMenuUI; // assign in Inspector
    [SerializeField] private GameObject GameOverUI; // assign in Inspector
    [SerializeField] private GameObject QuitMenuUI; // assign in Inspector


    private bool isPaused = false;
    // --- double-press-to-quit state ---
    [SerializeField] private float doubleTapWindow = 0.6f; // seconds
    private float lastEscapeTime = -10f;

    private void Update()
    {
        /*if (targetObject == null)
        {
            Debug.Log("Player Lost!");
            GameOverUI.SetActive(true);
            // Perform actions after destruction, e.g., disable this script
            enabled = false;
        }*/

        // Toggle pause with P
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
        // Quit on double ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenuUI != null) QuitMenuUI.SetActive(true);
            Debug.Log("Double tap ESC again to quit.");
            if (Time.time - lastEscapeTime <= doubleTapWindow)
            {
                // second press within window -> quit
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            else
            {
                lastEscapeTime = Time.time;
                Debug.Log("Double Tap ESC again to quit.");
            }
        }
    }

    public void PauseGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    private void OnDisable()
    {
        if (isPaused) Time.timeScale = 1f;
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

}



