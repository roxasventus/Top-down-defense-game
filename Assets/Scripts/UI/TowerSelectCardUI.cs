using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerSelectCardUI : MonoBehaviour
{
    [Tooltip("해당 타워의 TowerData: 카드에 표시할 정보")]
    [SerializeField] private TowerData towerData;
    [Tooltip("카드 안의 IconImage: 타워 아이콘")]
    [SerializeField] private Image iconImage;
    [Tooltip("카드 안의 NameText: 타워 이름")]
    [SerializeField] private TMP_Text nameText;
    [Tooltip("카드 안의 CostText: 설치 비용")]
    [SerializeField] private TMP_Text costText;
    [Tooltip("카드 루트의 CanvasGroup: 골드 부족 시 투명도 조절")]
    [SerializeField] private CanvasGroup canvasGroup;

    public TowerData Data => towerData;

    private void Start()
    {
        InitializeUI();
        SubscribeGoldChanged();
        RefreshAffordableState();
    }

    private void OnDestroy()
    {
        UnsubscribeGoldChanged();
    }

    private void InitializeUI()
    {
        if (iconImage == null)
        {
            iconImage = GetComponentInChildren<Image>();
        }

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (towerData == null)
        {
            Debug.LogWarning($"TowerSelectCardUI on '{name}' has no TowerData.");
            SetText(nameText, string.Empty);
            SetText(costText, string.Empty);
            SetAffordableVisual(false);
            return;
        }

        if (iconImage != null)
        {
            iconImage.sprite = towerData.Icon;
            iconImage.enabled = towerData.Icon != null;
        }

        SetText(nameText, towerData.DisplayName);
        SetText(costText, towerData.Cost.ToString());
    }

    private void SubscribeGoldChanged()
    {
        if (GoldManager.Instance == null)
        {
            Debug.LogWarning($"TowerSelectCardUI '{name}' could not subscribe: GoldManager.Instance is null.");
            return;
        }

        GoldManager.Instance.OnGoldChanged += HandleGoldChanged;
    }

    private void UnsubscribeGoldChanged()
    {
        if (GoldManager.Instance == null)
        {
            return;
        }

        GoldManager.Instance.OnGoldChanged -= HandleGoldChanged;
    }

    private void HandleGoldChanged(int currentGold)
    {
        RefreshAffordableState();
    }

    private void RefreshAffordableState()
    {
        if (towerData == null || GoldManager.Instance == null)
        {
            SetAffordableVisual(false);
            return;
        }

        SetAffordableVisual(GoldManager.Instance.CanSpend(towerData.Cost));
    }

    private void SetAffordableVisual(bool canAfford)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = canAfford ? 1f : 0.45f;
        }
    }

    private void SetText(TMP_Text targetText, string value)
    {
        if (targetText != null)
        {
            targetText.text = value;
        }
    }
}
