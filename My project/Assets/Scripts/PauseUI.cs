using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.ResumeGame();
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            GameManager.ResetGame();
            SceneLoder.LoadScene(SceneLoder.Scene.GameMenueScene);
        });
    }

    private void Start()
    {
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameResumed += GameManager_OnGameResumed;

        Hide();
    }

    public void GameManager_OnGamePaused(object sender, System.EventArgs e)
    {
        Show();
    }

    public void GameManager_OnGameResumed(object sender, System.EventArgs e)
    {
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        resumeButton.Select();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
