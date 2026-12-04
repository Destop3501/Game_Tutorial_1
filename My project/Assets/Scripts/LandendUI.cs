using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LandendUI : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI landingStatusText;
    [SerializeField] public TextMeshProUGUI titleLandedText;
    [SerializeField] public TextMeshProUGUI buttonText;
    [SerializeField] private Button buttonRestart;

    private Action nextButtonClickAction;

    private void Awake()
    {
        buttonRestart.onClick.AddListener(() =>
        {
            nextButtonClickAction();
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
            nextButtonClickAction = GameManager.Instance.NextLevelPlay;
            buttonText.text = "NEXT";
        }
        else
        {
            titleLandedText.text = "<color=#ff0000>CRASHED</color>";
            nextButtonClickAction = GameManager.Instance.RestartGame;
            buttonText.text = "RESTART";
        }

        landingStatusText.text = Mathf.Round(e.landingSpeed * 2f) + "\n" + 
                                 Mathf.Round(e.landingAngle * 100f) + "\n" +
                                 "x" + e.landingPadMutifier + "\n" +
                                 GameManager.Instance.GetScore();

        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
        buttonRestart.Select();
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
