using Saves;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoSingleton<ScenesManager>
{
    public const string MAIN_MENU_SCENE_NAME = "MainMenu";
    public const string GAME_SCENE_NAME = "GameScene";

    public static void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void LoadGameScene()
    {
        SceneManager.LoadScene(GAME_SCENE_NAME);
    }
    public void LoadMenuScene()
    {
        SceneManager.LoadScene(MAIN_MENU_SCENE_NAME);
    }
    public void StartNewGame()
    {
        GameStartInfo.ResumeOldGame = false;
        LoadGameScene();
    }
}