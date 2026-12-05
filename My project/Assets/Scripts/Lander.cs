using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    private const float GRAVITY_NORMAL = 0.7f;

    public static Lander Instance { get; private set; }

    public event EventHandler OnUpForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler OnCoinPickup;
    public event EventHandler OnFuelPickup;
    public event EventHandler OnPlayingTrust;
    public event EventHandler<OnPlayingActiveEventArgs> OnPlayingActive;
    public event EventHandler<OnLandedEventArgs> OnLanded;

    public class OnLandedEventArgs : EventArgs
    {
        public LanderStatus landedStatus;
        public int score;
        public float landingAngle;
        public float landingSpeed;
        public float landingPadMutifier;
    }
    public class OnPlayingActiveEventArgs : EventArgs
    {
        public State state;
    }

    public enum LanderStatus
    {
        Success,
        WrongPlace,
        ToSteepAngle,
        ToFast
    }

    public enum State
    {
        WaitingToStart,
        Playing,
        GameOver
    }

    private State state;

    private Rigidbody2D landerRigidbody2D;
    protected float upwordforce = 1000f;
    protected float rotation = 100;
    private LandingPad landPad;

    private float fuelAmount;
    private float fuelAmountMax = 10f;

    private float fuelConsumtionRate = 1f;
    private float fuelTankVolume = 10f;

    private float movementThreshold = 0.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Instance = this;
        landerRigidbody2D = GetComponent<Rigidbody2D>();
        landerRigidbody2D.gravityScale = 0f;

        state = State.WaitingToStart;

        fuelAmount = fuelAmountMax;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        switch(state)
        {
            case State.WaitingToStart:
                if (GameInput.Instance.IsLanderUpPressed() ||
                    GameInput.Instance.IsLanderLeftPressed() ||
                    GameInput.Instance.IsLanderRightPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero)
                {
                    ConsumtionFuel(fuelConsumtionRate);
                    landerRigidbody2D.gravityScale = GRAVITY_NORMAL;

                    SetState(State.Playing);
                }
                break;
            case State.Playing:
                if (fuelAmount <= 0f)
                {
                    return;
                }

                if (GameInput.Instance.IsLanderUpPressed() ||
                    GameInput.Instance.IsLanderLeftPressed() ||
                    GameInput.Instance.IsLanderRightPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero)
                {
                    ConsumtionFuel(fuelConsumtionRate);
                }

                if (GameInput.Instance.IsLanderUpPressed() || GameInput.Instance.GetMovementInputVector2().y > movementThreshold)
                {
                    landerRigidbody2D.AddForce(upwordforce * transform.up * Time.deltaTime);
                    OnUpForce?.Invoke(this, EventArgs.Empty);
                    OnPlayingTrust?.Invoke(this, EventArgs.Empty);
                }
                if (GameInput.Instance.IsLanderLeftPressed() || GameInput.Instance.GetMovementInputVector2().x < -movementThreshold)
                {
                    landerRigidbody2D.AddTorque(+rotation * Time.deltaTime);
                    OnPlayingTrust?.Invoke(this, EventArgs.Empty);
                    OnLeftForce?.Invoke(this, EventArgs.Empty);
                }
                if (GameInput.Instance.IsLanderRightPressed() || GameInput.Instance.GetMovementInputVector2().x > movementThreshold)
                {
                    OnPlayingTrust?.Invoke(this, EventArgs.Empty);
                    landerRigidbody2D.AddTorque(-rotation * Time.deltaTime);
                    OnRightForce?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GameOver:
                break;
        }
    }

        
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        landPad = collision2D.gameObject.GetComponent<LandingPad>();
        if (collision2D.gameObject.tag != "LandingPad")
        {
            Debug.Log("Crashed");
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                landedStatus = LanderStatus.WrongPlace,
                landingAngle = 0f,
                landingSpeed = 0f,
                landingPadMutifier = 0,
                score = 0
            });
            SetState(State.GameOver);
            return;
        }
        float softHandling = 4f;
        float relativeVelocity = collision2D.relativeVelocity.magnitude;
        if (relativeVelocity > softHandling)
        {
            Debug.Log("You Crashed");
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                landedStatus = LanderStatus.ToFast,
                landingAngle = 0f,
                landingSpeed = relativeVelocity,
                landingPadMutifier = 0,
                score = 0
            });
            SetState(State.GameOver);
            return;
        }

        float dotVecter2D = Vector2.Dot(Vector2.up, transform.up);
        float minDotVector = 0.95f;
        if (dotVecter2D < minDotVector)
        {

            Debug.Log("You Crashed");
            Debug.Log(dotVecter2D);
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                landedStatus = LanderStatus.ToSteepAngle,
                landingAngle = dotVecter2D,
                landingSpeed = 0f,
                landingPadMutifier = 0,
                score = 0
            });
            SetState(State.GameOver);
            return;
        }

        float MaxScoreLandingAmount = 100f;
        float scoreDotVectorMultiplier = 10f;
        float LandingAnglescore = MaxScoreLandingAmount - Mathf.Abs(dotVecter2D - 1f) * scoreDotVectorMultiplier * MaxScoreLandingAmount;

        float MaxScoreLandingSpeed = 100f;
        float LandingSpeedScore = (softHandling - relativeVelocity) * MaxScoreLandingSpeed;

        int score = Mathf.RoundToInt((LandingAnglescore + LandingSpeedScore) * landPad.getScoreMutifier());
        Debug.Log("You Landed Successfully with a score of: " + score);
        OnLanded?.Invoke(this, new OnLandedEventArgs {
            landedStatus = LanderStatus.Success,
            landingAngle = dotVecter2D,
            landingSpeed = relativeVelocity,
            landingPadMutifier = landPad.getScoreMutifier(),
            score = score 
        });
        SetState(State.GameOver);
    }

    private void OnTriggerEnter2D(Collider2D collision2D)
    {
        if(collision2D.gameObject.TryGetComponent(out FuelPicker fuelPicker))
        {
            fuelAmount += fuelTankVolume;
            if (fuelAmount > fuelAmountMax)
            {
                fuelAmount = fuelAmountMax;
            }
            fuelPicker.DestroySelf();
            OnFuelPickup?.Invoke(this, EventArgs.Empty);
        }
        if(collision2D.gameObject.TryGetComponent(out CoinPicker coinPicker))
        {
            OnCoinPickup?.Invoke(this, EventArgs.Empty);
            coinPicker.DestroySelf();
        }
    }

    private void SetState(State newState)
    {
        state = newState;
        OnPlayingActive?.Invoke(this, new OnPlayingActiveEventArgs
        {
            state = state
        });

    }

    private void ConsumtionFuel(float fuelConsumtion)
    {
        fuelAmount -= fuelConsumtion * Time.deltaTime;
    }

    public float GetSpeedX()
    {
        return landerRigidbody2D.linearVelocityX;
    }

    public float GetSpeedY()
    {
        return landerRigidbody2D.linearVelocityY;
    }

    //public float GetFuelAmount()
    //{
    //    return fuelAmount;
    //}

    public float GetFuelAmountNomalized()
    {
        return fuelAmount / fuelAmountMax;
    }
}
