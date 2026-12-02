using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private static int levelNumber = 1;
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
    
        LoadGameLevel();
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
        foreach(GameLevel gameLevel in gameLevels)
        {
            if (gameLevel.GetLevelNumber() == levelNumber)
            {
                GameLevel spawnGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);
                Lander.Instance.transform.position = spawnGameLevel.GetLanderStartPosition();
                cineMachineCamera.Target.TrackingTarget = spawnGameLevel.GetCameraStartPosition();
                CineMachineCameraZoom.Instance.SetOthigraphicSize(spawnGameLevel.GetStartingZoom());
            }
        }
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

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    public void NextLevelPlay()
    {
        levelNumber++;
        SceneManager.LoadScene(0);
    }

    public int GetLevelNumber()
    {
        return levelNumber;
    }
}
