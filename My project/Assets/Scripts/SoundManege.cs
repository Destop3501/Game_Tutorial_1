using UnityEngine;

public class SoundManege : MonoBehaviour
{

    [SerializeField] private AudioClip coinPickupSound;
    [SerializeField] private AudioClip fuelPickupSound;
    [SerializeField] private AudioClip CrashSound;
    [SerializeField] private AudioClip LandingSound;

    private void Start()
    {
        Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;
        Lander.Instance.OnFuelPickup += Lander_OnFuelPickup;
        Lander.Instance.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnFuelPickup(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(fuelPickupSound, Camera.main.transform.position);
    }

    private void Lander_OnCoinPickup(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(coinPickupSound, Camera.main.transform.position);
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.landedStatus)
        {
            case Lander.LanderStatus.Success:
                AudioSource.PlayClipAtPoint(LandingSound, Camera.main.transform.position);
                break;
            case Lander.LanderStatus.ToSteepAngle:
            case Lander.LanderStatus.ToFast:
            case Lander.LanderStatus.WrongPlace:
                AudioSource.PlayClipAtPoint(CrashSound, Camera.main.transform.position);
                break;
        }
    }
}
