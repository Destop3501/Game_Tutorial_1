using UnityEngine;
using System;

public class SoundManege : MonoBehaviour
{
    public static SoundManege Instance { get; private set; }

    private static int soundVolume = 6;

    private const int MAX_SOUND_VOLUME = 10;

    public event EventHandler OnSoundVolumeChanged;

    [SerializeField] private AudioClip coinPickupSound;
    [SerializeField] private AudioClip fuelPickupSound;
    [SerializeField] private AudioClip CrashSound;
    [SerializeField] private AudioClip LandingSound;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;
        Lander.Instance.OnFuelPickup += Lander_OnFuelPickup;
        Lander.Instance.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnFuelPickup(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(fuelPickupSound, Camera.main.transform.position, GetSoundVolumeNormalized());
    }

    private void Lander_OnCoinPickup(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(coinPickupSound, Camera.main.transform.position, GetSoundVolumeNormalized());
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.landedStatus)
        {
            case Lander.LanderStatus.Success:
                AudioSource.PlayClipAtPoint(LandingSound, Camera.main.transform.position, GetSoundVolumeNormalized());
                break;
            case Lander.LanderStatus.ToSteepAngle:
            case Lander.LanderStatus.ToFast:
            case Lander.LanderStatus.WrongPlace:
                AudioSource.PlayClipAtPoint(CrashSound, Camera.main.transform.position, GetSoundVolumeNormalized());
                break;
        }
    }

    public void ChangeSoundVolume()
    {
        soundVolume = (soundVolume + 1) % (MAX_SOUND_VOLUME);
        OnSoundVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int  GetSoundVolume()
    {
        return soundVolume; 
    }

    public float GetSoundVolumeNormalized()
    {
        return (float)soundVolume / MAX_SOUND_VOLUME;
    }
}
