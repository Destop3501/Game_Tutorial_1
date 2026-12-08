using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button SoundVolumeButton;
    [SerializeField] private TextMeshProUGUI SoundVolumeText;
    [SerializeField] private Button MusicVolumeButton;
    [SerializeField] private TextMeshProUGUI MusicVolumeText; 

    private void Awake()
    {
        SoundVolumeButton.onClick.AddListener(() =>
        {
            SoundManege.Instance.ChangeSoundVolume();
            SoundVolumeText.text = "SOUND " + SoundManege.Instance.GetSoundVolume().ToString();
        });
        MusicVolumeButton.onClick.AddListener(() =>
        {
            MusicManeger.Instance.ChangeMusicVolume();
            MusicVolumeText.text = "MUSIC " + MusicManeger.Instance.GetMusicVolume().ToString();
        });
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

        SoundVolumeText.text = "SOUND " + SoundManege.Instance.GetSoundVolume().ToString();
        MusicVolumeText.text = "MUSIC " + MusicManeger.Instance.GetMusicVolume().ToString();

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
