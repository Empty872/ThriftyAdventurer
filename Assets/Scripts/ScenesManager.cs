using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager: MonoSingleton<ScenesManager>
{
    public const string MAIN_MENU_SCENE_NAME = "MainMenu";
    public const string GAME_SCENE_NAME = "GameScene";
    public static void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public static void LoadGameScene()
    {
        SceneManager.LoadScene(GAME_SCENE_NAME);
    }
    public static void LoadMenuScene()
    {
        SceneManager.LoadScene(MAIN_MENU_SCENE_NAME);
    }
}