using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private TextMeshProUGUI GameOverScore;

    private void Awake()
    {
        mainMenuButton.onClick.AddListener(() =>
        {
            GameManager.ResetGame();
            SceneLoder.LoadScene(SceneLoder.Scene.GameMenueScene);
        });
    }

    private void Start()
    {
        GameOverScore.text = "Final Score: " + GameManager.Instance.GetTotalScore().ToString();
        mainMenuButton.Select();
    }
}
