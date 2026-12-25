using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunSummaryUI : MonoBehaviour
{
    public GameObject PanelRoot;
    public TextMeshProUGUI FloorText;
    public TextMeshProUGUI TimeText;
    public TextMeshProUGUI KillsText;
    public TextMeshProUGUI CrystalsText;
    public Button RestartButton;
    private void Awake()
    {
        if (PanelRoot != null)
        {
            PanelRoot.SetActive(false);
        }
        if (RestartButton != null)
        {
            RestartButton.onClick.RemoveAllListeners();
            RestartButton.onClick.AddListener(OnRestartClicked);
        }
    }
    public void ShowSummary(int floorNumber, float durationSec, int killsCount, int earnedCrystals, int totalCrystals, string outcome)
    {
        if (PanelRoot == null)
        {
            return;
        }
        if (FloorText != null)
        {
            FloorText.text = $"Floor: {floorNumber} ({outcome})";
        }
        if (TimeText != null)
        {
            TimeText.text = $"Time: {Mathf.FloorToInt(durationSec)}s";
        }
        if (KillsText != null)
        {
            KillsText.text = $"Kills: {killsCount}";
        }
        if (CrystalsText != null)
        {
            CrystalsText.text = $"Crystals: +{earnedCrystals} (Total: {totalCrystals})";
        }
        PanelRoot.SetActive(true);
        Time.timeScale = 0f;
    }
    private void OnRestartClicked()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.InstantRestart();
        }
    }
}