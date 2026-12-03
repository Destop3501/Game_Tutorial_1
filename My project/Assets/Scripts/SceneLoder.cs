using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoder
{
    public enum Scene
    {
        GameScene,
        MainMenueScene
    }

    public static void LoadScene(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }
}
