using UnityEngine;
using System;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnPauseAction;

    private InputSystem inputSystem;

    private void Awake()
    {
        Instance = this;
        inputSystem = new InputSystem();
        inputSystem.Enable();

        inputSystem.Player.Pause.performed += Pause_Perfomed;
    }

    private void Pause_Perfomed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }

    public void OnDestroy()
    {
        inputSystem.Disable();
    }

    public bool IsLanderUpPressed()
    {
        return inputSystem.Player.LanderUp.IsPressed();
    }

    public bool IsLanderLeftPressed()
    {
        return inputSystem.Player.LanderLeft.IsPressed();
    }

    public bool IsLanderRightPressed()
    {
        return inputSystem.Player.LanderRight.IsPressed();
    }

    public Vector2 GetMovementInputVector2()
    {
        return inputSystem.Player.Movement.ReadValue<Vector2>();
    }
}
