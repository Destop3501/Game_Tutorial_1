using UnityEngine;
using System;

public class MusicManeger : MonoBehaviour
{
    public static MusicManeger Instance { get; private set; }

    private const int MAX_MUSIC_VOLUME = 10;
    private static int musicVolume = 6;

    private static float musicTime;

    public event EventHandler OnMusicVolumeChanged;

    private AudioSource musicManager;

    private void Awake()
    {
        Instance = this;
        musicManager = GetComponent<AudioSource>();
        musicManager.time = musicTime;
    }

    private void Start()
    {
        musicManager.volume = GetMusicVolumeNormalized();
    }

    private void Update()
    {
        musicTime = musicManager.time;
    }

    public void ChangeMusicVolume()
    {
        musicVolume = (musicVolume + 1) % (MAX_MUSIC_VOLUME);
        musicManager.volume = GetMusicVolumeNormalized();
        OnMusicVolumeChanged?.Invoke(this, EventArgs.Empty);
    }
    
    public int GetMusicVolume()
    {
        return musicVolume;
    }

    public float GetMusicVolumeNormalized()
    {
        return (float)musicVolume / MAX_MUSIC_VOLUME;
    }
}
