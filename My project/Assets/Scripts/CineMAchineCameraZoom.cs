using unity.Cinemachine;
using UnityEngine;

public class CineMachineCameraZoom : MonoBehaviour
{
    private float NOMAL_ZOOM = 10f;

    public static CineMachineCameraZoom Instance { get; private set; }

    [SerializeField] private CinemachineCamera cineMachineCamera;

    private float playingZoom = 10f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        cineMachineCamera.Lens.OrthographicSize = playingZoom;
    }

    public float SetOthigraphicSize(float zoom)
    {
        this.playingZoom = zoom;
    }

    public float SetNomalZoom()
    {
        this.playingZoom = NOMAL_ZOOM;
    }
}
