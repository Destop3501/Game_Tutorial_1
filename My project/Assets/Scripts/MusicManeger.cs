using UnityEngine;

public class MusicManeger : MonoBehaviour
{
    private static float musicTime;

    private AudioSource musicManager;

    private void Awake()
    {
        musicManager = GetComponent<AudioSource>();
        musicManager.time = musicTime;
    }

    private void Update()
    {
        musicTime = musicManager.time;
    }
}
