using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class LevelManager : MonoBehaviour
{
    //Levels Enum, in order they should appear in game
    public enum Levels
    {
        StartMenu = 0,
        Level1 = 1,
        Level2 = 2,
        Level3 = 3,
        Level4 = 4,
        Level5 = 5
    }

    //Singleton implementation + level persistence
    public static LevelManager Instance { get; private set; }
    
    public GameObject VictoryScreen;
    public GameObject GameOverScreen;
    
    private Levels currentLevel = Levels.StartMenu;
    //Scene Names (TODO: Change as necessary)
    private string StartMenuName = "StartMenu";
    private string Level1Name = "TestScene1";
    private string Level2Name = "TestScene2";
    private string Level3Name = "TestScene3";
    private string Level4Name = "TestScene4";
    private string Level5Name = "TestScene5";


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
        try
        {
            AsyncOperation sceneLoader = SceneManager.LoadSceneAsync(sceneName);
            //sceneLoader.progress -> value between 0 and 0.9
            //sceneLoader.isDone
            //sceneLoader.allowSceneActivation
        }
        catch (Exception e) //Reload Main Menu if Scene not found
        {
            Debug.Log("Loading Error: " + e.Message);
            AsyncOperation sceneLoader = SceneManager.LoadSceneAsync(StartMenuName);
        }
    }

    public void NextLevel()
    {
        switch(currentLevel)
        {
            //TODO: Change level names to proper scene names
            case Levels.StartMenu:
                currentLevel = Levels.Level1;
                ChangeLevel(Level1Name);
                break;
            case Levels.Level1:
                currentLevel = Levels.Level2;
                ChangeLevel(Level2Name);
                break;
            case Levels.Level2:
                currentLevel = Levels.Level3;
                ChangeLevel(Level3Name);
                break;
            case Levels.Level3:
                currentLevel = Levels.Level4;
                ChangeLevel(Level4Name);
                break;
            case Levels.Level4:
                currentLevel = Levels.Level5;
                ChangeLevel(Level5Name);
                break;
            case Levels.Level5:
                currentLevel = Levels.StartMenu;
                ChangeLevel(StartMenuName);
                break;
        }
        VictoryScreen.SetActive(false);
    }

    public void RestartLevel()
    {
        //TODO: Change level names to proper scene names
        switch (currentLevel)
        { 
            case Levels.Level1:
                ChangeLevel(Level1Name);
                break;
            case Levels.Level2:
                ChangeLevel(Level2Name);
                break;
            case Levels.Level3:
                ChangeLevel(Level3Name);
                break;
            case Levels.Level4:
                ChangeLevel(Level4Name);
                break;
            case Levels.Level5:
                ChangeLevel(Level5Name);
                break;
        }
        VictoryScreen.SetActive(false);
        GameOverScreen.SetActive(false);
    }

    //Quits the game
    public void QuitGame()
    {
        Application.Quit();
    }

    //Victory Screen When Level is Completed
    public void LevelComplete()
    {
        VictoryScreen.SetActive(true);
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        GameOverScreen.SetActive(true);
    }
}
