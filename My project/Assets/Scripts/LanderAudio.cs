using UnityEngine;

public class LanderAudio : MonoBehaviour
{
    [SerializeField] private AudioSource thrustSound;
    
    private void Start()
    {
        Lander.Instance.OnPlayingTrust += Lander_OnPlayingTrust;

        thrustSound.Pause();
    }

    private void Lander_OnPlayingTrust(object sender, System.EventArgs e)
    {
        if(!thrustSound.isPlaying)
        {
            thrustSound.Play();
        }
    }
}
