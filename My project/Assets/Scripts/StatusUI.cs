using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stetusTextMesh;
    [SerializeField] private GameObject SpeedLeftArrow;
    [SerializeField] private GameObject SpeedRightArrow;
    [SerializeField] private GameObject SpeedUpArrow;
    [SerializeField] private GameObject SpeedDownArrow;
    [SerializeField] private Image FuelBar;

    private void Update()
    {
        UpdateTextMesh();
    }

    private void UpdateTextMesh()
    {
        SpeedLeftArrow.SetActive(Lander.Instance.GetSpeedX() < 0);
        SpeedRightArrow.SetActive(Lander.Instance.GetSpeedX() > 0);
        SpeedUpArrow.SetActive(Lander.Instance.GetSpeedY() > 0);
        SpeedDownArrow.SetActive(Lander.Instance.GetSpeedY() < 0);

        FuelBar.fillAmount = Lander.Instance.GetFuelAmountNomalized();

        stetusTextMesh.text = GameManager.Instance.GetLevelNumber() + "\n" +
                              GameManager.Instance.GetScore() + "\n" +
                              Mathf.Round(GameManager.Instance.GetTime()) + "\n" +
                              Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedX() * 10f)) + "\n" +
                              Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedY() * 10f));
    }

}
