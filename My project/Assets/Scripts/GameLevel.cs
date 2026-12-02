using UnityEngine;

public class GameLevel : MonoBehaviour
{
    [SerializeField] private int levelNumber;
    [SerializeField] private Transform landerStartPositionTransform;
    [SerializeField] private Transform cameraStartPositionTransform;
    [SerializeField] private float zoomOutOrthographicSize; // Add this line to define the starting zoom value

    public int GetLevelNumber()
    {
        return levelNumber;
    }

    public Vector3 GetLanderStartPosition()
    {
        return landerStartPositionTransform.position;
    }

    public Transform GetCameraStartPosition()
    {
        return cameraStartPositionTransform;
    }

    public float GetStartingZoom()
    {
        return zoomOutOrthographicSize; // Replace with actual starting zoom value
    }
}
