using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardUI : MonoBehaviour
{
    public GameObject PanelRoot;
    public RewardSystem RewardGenerator;
    public PlayerController PlayerCtrl;
    public Button[] RewardButtons = new Button[3];
    public Image[] RewardIcons = new Image[3];
    public TextMeshProUGUI[] RewardLabels = new TextMeshProUGUI[3];
    private readonly List<ItemData> _currentOffers = new List<ItemData>();
    private System.Random _uiRandom;
    private void Awake()
    {
        _uiRandom = new System.Random(4471);
        if (PanelRoot != null)
        {
            PanelRoot.SetActive(false);
        }
    }
    public void OpenRewards(int seedSalt)
    {
        if (RewardGenerator == null || PlayerCtrl == null || PanelRoot == null)
        {
            return;
        }
        _uiRandom = new System.Random(GameManager.Instance.RunSeed + seedSalt);
        _currentOffers.Clear();
        _currentOffers.AddRange(RewardGenerator.RollThreeRewards(_uiRandom));
        for (int i = 0; i < RewardButtons.Length; i++)
        {
            int index = i;
            bool hasItem = i < _currentOffers.Count;
            RewardButtons[i].gameObject.SetActive(hasItem);

            if (!hasItem)
            {
                continue;
            }
            ItemData item = _currentOffers[i];
            if (RewardIcons[i] != null)
            {
                RewardIcons[i].sprite = item.Icon;
            }
            if (RewardLabels[i] != null)
            {
                string tag = item.IsCurse ? " [CURSE]" : "";
                RewardLabels[i].text = $"{item.Title} ({item.Rarity}){tag}";
            }
            RewardButtons[i].onClick.RemoveAllListeners();
            RewardButtons[i].onClick.AddListener(() => SelectItem(index));
        }
        PanelRoot.SetActive(true);
        Time.timeScale = 0f;
    }
    private void SelectItem(int index)
    {
        if (index >= 0 && index < _currentOffers.Count && PlayerCtrl != null)
        {
            PlayerCtrl.AddItem(_currentOffers[index]);
        }
        PanelRoot.SetActive(false);
        Time.timeScale = 1f;
    }
}