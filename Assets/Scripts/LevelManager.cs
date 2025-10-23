using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    //Singleton implementation + level persistence
    public static LevelManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Changes level to the level specified in the string parameter
    public void ChangeLevel(string sceneName)
    {
        AsyncOperation sceneLoader = SceneManager.LoadSceneAsync(sceneName);
        //sceneLoader.progress -> value between 0 and 0.9
        //sceneLoader.isDone
        //sceneLoader.allowSceneActivation

    }

    //Quits the game
    public void QuitGame()
    {
        Application.Quit();
    }
}
