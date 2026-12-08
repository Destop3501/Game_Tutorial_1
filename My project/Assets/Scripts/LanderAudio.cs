using UnityEngine;

public class LanderAudio : MonoBehaviour
{
    [SerializeField] private AudioSource thrustSound;
    
    private void Start()
    {
        Lander.Instance.OnPlayingTrust += Lander_OnPlayingTrust;
        SoundManege.Instance.OnSoundVolumeChanged += SoundManager_OnSoundVolumeChanged;

        thrustSound.Pause();
    }

    private void SoundManager_OnSoundVolumeChanged(object sender, System.EventArgs e)
    {
        thrustSound.volume = SoundManege.Instance.GetSoundVolumeNormalized();
    }

    private void Lander_OnPlayingTrust(object sender, System.EventArgs e)
    {
        if(!thrustSound.isPlaying)
        {
            thrustSound.Play();
        }
    }
}
