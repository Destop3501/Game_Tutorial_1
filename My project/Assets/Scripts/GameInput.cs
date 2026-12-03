using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private InputSystem inputSystem;

    private void Awake()
    {
        Instance = this;
        inputSystem = new InputSystem();
        inputSystem.Enable();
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
