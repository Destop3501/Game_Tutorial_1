using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event EventHandler OnGamePaused;
    public event EventHandler OnGameResumed;

    private static int levelNumber = 1;
    private static int totalScore = 0;

    public static void ResetGame()
    {
        levelNumber = 1;
        totalScore = 0;
    }

    [SerializeField] private List<GameLevel> gameLevels;
    [SerializeField] private CinemachineCamera cineMachineCamera;


    private int score = 0;
    private float time;
    private bool isPlaying = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (isPlaying)
        {
            time += Time.deltaTime;
        }
    }

    private void Start()
    {
        Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;
        Lander.Instance.OnLanded += Lander_OnLanded;
        Lander.Instance.OnPlayingActive += Lander_OnPlayingActive;

        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;

        LoadGameLevel();
    }

    private void GameInput_OnPauseAction(object sender, System.EventArgs e)
    {
        PauseResumeGame();
    }

    private void Lander_OnPlayingActive(object sender, Lander.OnPlayingActiveEventArgs e)
    {
        if (e.state == Lander.State.Playing)
        {
            isPlaying = true;
            cineMachineCamera.Target.TrackingTarget = Lander.Instance.transform;
            CineMachineCameraZoom.Instance.SetNormalZoom();
        }
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        AddScore(e.score);
    }

    private void Lander_OnCoinPickup(object sender, System.EventArgs e)
    {
        AddScore(500);
    }

    private void LoadGameLevel()
    {
        GameLevel gameLevel = GetGameLevel();
        GameLevel spawnGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);
        Lander.Instance.transform.position = spawnGameLevel.GetLanderStartPosition();
        cineMachineCamera.Target.TrackingTarget = spawnGameLevel.GetCameraStartPosition();
        CineMachineCameraZoom.Instance.SetOthigraphicSize(spawnGameLevel.GetStartingZoom());
    }

    private GameLevel GetGameLevel()
    {
        foreach (GameLevel gameLevel in gameLevels)
        {
            if (gameLevel.GetLevelNumber() == levelNumber)
            {
                return gameLevel;
            }
        }
        return null;
    }

    public void AddScore(int addScoreAmount)
    {
        score += addScoreAmount;
        Debug.Log("Score: " + score);
    }

    public int GetScore()
    {
        return score;
    }

    public float GetTime()
    {
        return time;
    }

    public int GetTotalScore()
    {
        return totalScore;
    }

    public void RestartGame()
    {
        SceneLoder.LoadScene(SceneLoder.Scene.GameScene);
    }

    public void NextLevelPlay()
    {
        levelNumber++;
        totalScore += score;

        if (GetGameLevel() == null)
        {
            SceneLoder.LoadScene(SceneLoder.Scene.GameOverScene);
            return;
        }
        else
        {
            SceneLoder.LoadScene(SceneLoder.Scene.GameScene);
        }
    }

    public int GetLevelNumber()
    {
        return levelNumber;
    }

    public void PauseResumeGame()
    {
        if (Time.timeScale == 0f)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        OnGameResumed?.Invoke(this, EventArgs.Empty);
    }
}
