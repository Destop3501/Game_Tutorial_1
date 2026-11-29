using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LandendUI : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI landingStatusText;
    [SerializeField] public TextMeshProUGUI titleLandedText;
    [SerializeField] private Button buttonRestart;

    private void Awake()
    {
        buttonRestart.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
        });
    }

    private void Start()
    {
        Lander.Instance.OnLanded += HandleOnLanded;
        Hide();
    }
    private void HandleOnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        if (e.landedStatus == Lander.LanderStatus.Success)
        {
            titleLandedText.text = "SUCCESSFUL LANDING";
        }
        else
        {
            titleLandedText.text = "<color=#ff0000>CRASHED</color>";
        }

        landingStatusText.text = Mathf.Round(e.landingSpeed * 2f) + "\n" + 
                                 Mathf.Round(e.landingAngle * 100f) + "\n" +
                                 "x" + e.landingPadMutifier + "\n" +
                                 e.score;

        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
