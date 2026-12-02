using Unity.Cinemachine;
using UnityEngine;

public class CineMachineCameraZoom : MonoBehaviour
{
    private float NOMAL_ZOOM = 10f;

    public static CineMachineCameraZoom Instance { get; private set; }

    [SerializeField] private CinemachineCamera cineMachineCamera;

    private float playingZoom = 10f;
    private float zoomSpeed = 2f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        cineMachineCamera.Lens.OrthographicSize = Mathf.Lerp(cineMachineCamera.Lens.OrthographicSize, playingZoom, zoomSpeed * Time.deltaTime);
    }

    public void SetOthigraphicSize(float zoom)
    {
        this.playingZoom = zoom;
    }

    public void SetNormalZoom()
    {
        this.playingZoom = NOMAL_ZOOM;
    }
}
