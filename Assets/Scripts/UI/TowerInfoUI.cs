using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerInfoUI : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private TextMeshProUGUI towerNameText;
    [SerializeField] private TextMeshProUGUI towerStatsText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TextMeshProUGUI upgradeButtonText;
    [SerializeField] private string emptyText = "마법소녀를\n선택하세요";

    private TowerSelectionManager selectionManager;
    private Tower currentTower;
    private Coroutine selectionSubscribeCoroutine;
    private bool isSelectionEventSubscribed;
    private bool isGoldEventSubscribed;

    private void OnEnable()
    {
        SubscribeToSelectionEvents();
        SubscribeToGoldEvents();

        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
        }

        StartSelectionSubscribeRetry();
        RefreshCurrentSelection();
    }

    private void Start()
    {
        RefreshCurrentSelection();
    }

    private void OnDisable()
    {
        UnsubscribeFromSelectionEvents();
        UnsubscribeFromGoldEvents();
        UnsubscribeFromCurrentTowerUpgrade();
        currentTower = null;
        StopSelectionSubscribeRetry();

        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveListener(OnUpgradeButtonClicked);
        }
    }

    private void SubscribeToSelectionEvents()
    {
        if (isSelectionEventSubscribed)
        {
            return;
        }

        selectionManager = TowerSelectionManager.Instance;

        if (selectionManager == null)
        {
            return;
        }

        selectionManager.OnTowerSelected += ShowTowerInfo;
        selectionManager.OnTowerDeselected += ClearInfo;
        isSelectionEventSubscribed = true;
    }

    private void UnsubscribeFromSelectionEvents()
    {
        if (selectionManager == null || !isSelectionEventSubscribed)
        {
            isSelectionEventSubscribed = false;
            selectionManager = null;
            return;
        }

        selectionManager.OnTowerSelected -= ShowTowerInfo;
        selectionManager.OnTowerDeselected -= ClearInfo;
        isSelectionEventSubscribed = false;
        selectionManager = null;
    }

    private void StartSelectionSubscribeRetry()
    {
        if (isSelectionEventSubscribed || selectionSubscribeCoroutine != null)
        {
            return;
        }

        selectionSubscribeCoroutine = StartCoroutine(SubscribeToSelectionEventsWhenReady());
    }

    private void StopSelectionSubscribeRetry()
    {
        if (selectionSubscribeCoroutine == null)
        {
            return;
        }

        StopCoroutine(selectionSubscribeCoroutine);
        selectionSubscribeCoroutine = null;
    }

    private IEnumerator SubscribeToSelectionEventsWhenReady()
    {
        const float warningDelay = 1f;
        float warningTime = Time.realtimeSinceStartup + warningDelay;
        bool hasLoggedWarning = false;

        while (isActiveAndEnabled && !isSelectionEventSubscribed)
        {
            SubscribeToSelectionEvents();

            if (isSelectionEventSubscribed)
            {
                RefreshCurrentSelection();
                break;
            }

            if (!hasLoggedWarning && Time.realtimeSinceStartup >= warningTime)
            {
                Debug.LogWarning("TowerInfoUI could not find TowerSelectionManager.Instance.");
                hasLoggedWarning = true;
            }

            yield return null;
        }

        selectionSubscribeCoroutine = null;
    }

    private void SubscribeToGoldEvents()
    {
        if (GoldManager.Instance == null || isGoldEventSubscribed)
        {
            return;
        }

        GoldManager.Instance.OnGoldChanged += HandleGoldChanged;
        isGoldEventSubscribed = true;
    }

    private void UnsubscribeFromGoldEvents()
    {
        if (GoldManager.Instance == null || !isGoldEventSubscribed)
        {
            isGoldEventSubscribed = false;
            return;
        }

        GoldManager.Instance.OnGoldChanged -= HandleGoldChanged;
        isGoldEventSubscribed = false;
    }

    private void RefreshCurrentSelection()
    {
        if (rootPanel != null)
        {
            rootPanel.SetActive(true);
        }

        Tower selectedTower = selectionManager != null ? selectionManager.SelectedTower : null;

        if (selectedTower == null)
        {
            ClearInfo();
            return;
        }

        ShowTowerInfo(selectedTower);
    }

    private void ShowTowerInfo(Tower tower)
    {
        if (rootPanel != null)
        {
            rootPanel.SetActive(true);
        }

        if (tower == null || tower.Data == null)
        {
            ClearInfo();
            return;
        }

        if (currentTower != tower)
        {
            UnsubscribeFromCurrentTowerUpgrade();
            currentTower = tower;
            SubscribeToCurrentTowerUpgrade();
        }

        TowerData data = tower.Data;
        TowerUpgrade upgrade = tower.Upgrade;

        if (towerNameText != null)
        {
            towerNameText.text = data.DisplayName;
        }

        if (towerStatsText != null)
        {
            int currentLevel = upgrade != null ? upgrade.CurrentLevel : 1;
            int maxLevel = upgrade != null ? upgrade.MaxLevel : 1;
            int currentDamage = upgrade != null ? upgrade.CurrentDamage : data.Damage;
            float currentAttackCooldown = upgrade != null ? upgrade.CurrentAttackCooldown : data.AttackCooldown;
            float currentAttackRange = upgrade != null ? upgrade.CurrentAttackRange : data.AttackRange;

            towerStatsText.text =
                $"Lv. {currentLevel}/{maxLevel}\n" +
                $"공격 타입: {data.AttackType}\n" +
                $"공격력: {currentDamage}\n" +
                $"공격 속도: {currentAttackCooldown}초\n" +
                $"사거리: {currentAttackRange}";
        }

        UpdateUpgradeButtonState();
    }

    private void ClearInfo()
    {
        UnsubscribeFromCurrentTowerUpgrade();
        currentTower = null;

        if (rootPanel != null)
        {
            rootPanel.SetActive(true);
        }

        if (towerNameText != null)
        {
            towerNameText.text = emptyText;
        }

        if (towerStatsText != null)
        {
            towerStatsText.text = "필드에 설치된 마법소녀를 클릭하면 정보가\n표시됩니다.";
        }

        UpdateUpgradeButtonState();
    }

    private void SubscribeToCurrentTowerUpgrade()
    {
        if (currentTower == null || currentTower.Upgrade == null)
        {
            return;
        }

        currentTower.Upgrade.OnUpgraded += HandleTowerUpgraded;
    }

    private void UnsubscribeFromCurrentTowerUpgrade()
    {
        if (currentTower == null || currentTower.Upgrade == null)
        {
            return;
        }

        currentTower.Upgrade.OnUpgraded -= HandleTowerUpgraded;
    }

    private void HandleTowerUpgraded(TowerUpgrade towerUpgrade)
    {
        if (currentTower == null || currentTower.Upgrade != towerUpgrade)
        {
            return;
        }

        ShowTowerInfo(currentTower);
    }

    private void HandleGoldChanged(int currentGold)
    {
        UpdateUpgradeButtonState();
    }

    private void UpdateUpgradeButtonState()
    {
        TowerUpgrade upgrade = currentTower != null ? currentTower.Upgrade : null;

        if (upgradeButton == null)
        {
            return;
        }

        if (upgrade == null)
        {
            upgradeButton.interactable = false;
            SetUpgradeButtonText("업그레이드");
            return;
        }

        if (upgrade.IsMaxLevel)
        {
            upgradeButton.interactable = false;
            SetUpgradeButtonText("MAX");
            return;
        }

        int cost = upgrade.GetNextUpgradeCost();
        upgradeButton.interactable = upgrade.CanUpgrade();
        SetUpgradeButtonText($"업그레이드 {cost}G");
    }

    private void SetUpgradeButtonText(string text)
    {
        if (upgradeButtonText != null)
        {
            upgradeButtonText.text = text;
        }
    }

    private void OnUpgradeButtonClicked()
    {
        if (currentTower == null || currentTower.Upgrade == null)
        {
            UpdateUpgradeButtonState();
            return;
        }

        if (currentTower.Upgrade.TryUpgrade())
        {
            ShowTowerInfo(currentTower);
            return;
        }

        UpdateUpgradeButtonState();
    }
}
