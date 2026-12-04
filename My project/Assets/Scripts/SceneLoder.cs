using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoder
{
    public enum Scene
    {
        GameScene,
        GameMenueScene,
        GameOverScene
    }

    public static void LoadScene(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }
}
