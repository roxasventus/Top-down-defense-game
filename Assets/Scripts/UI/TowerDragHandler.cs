using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("해당 타워의 TowerData: 어떤 타워를 배치할지 결정")]
    [SerializeField] private TowerData towerData;
    [Tooltip("카드 안의 IconImage: 카드 아이콘 표시용")]
    [SerializeField] private Image iconImage;
    [Tooltip("씬의 Canvas: 드래그 좌표 계산용")]
    [SerializeField] private Canvas parentCanvas;
    [Tooltip("비워도 됨 또는 프리뷰 프리팹: 드래그 중 따라다닐 오브젝트")]
    [SerializeField] private GameObject dragPreviewPrefab;
    [Tooltip("TowerSlot 레이어: 드롭 가능한 슬롯 판정")]
    [SerializeField] private LayerMask towerSlotLayer;
    [Tooltip("Main Camera: 마우스 위치를 월드 좌표로 변환")]
    [SerializeField] private Camera worldCamera;

    private GameObject dragPreviewInstance;
    private TowerDragPreview dragPreview;
    private bool isDragging;

    private void Awake()
    {
        if (worldCamera == null)
        {
            worldCamera = Camera.main;
        }

        if (parentCanvas == null)
        {
            parentCanvas = GetComponentInParent<Canvas>();
        }

        if (iconImage == null)
        {
            iconImage = GetComponent<Image>();
        }

        if (iconImage != null && towerData != null && towerData.Icon != null)
        {
            iconImage.sprite = towerData.Icon;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (towerData == null)
        {
            Debug.LogWarning("Tower drag cancelled: TowerData is null.");
            return;
        }

        GameObject previewSource = dragPreviewPrefab != null ? dragPreviewPrefab : towerData.TowerPrefab;
        if (previewSource == null)
        {
            Debug.LogWarning($"Tower drag cancelled for '{towerData.DisplayName}': preview prefab and tower prefab are null.");
            return;
        }

        isDragging = true;
        Vector3 worldPosition = TowerPlacementValidator.GetMouseWorldPosition(worldCamera);
        dragPreviewInstance = Instantiate(previewSource, worldPosition, Quaternion.identity);
        PreparePreview(dragPreviewInstance);
        UpdatePreviewValidity();

        Debug.Log($"Tower drag started: {towerData.DisplayName}");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || dragPreviewInstance == null)
        {
            return;
        }

        Vector3 worldPosition = TowerPlacementValidator.GetMouseWorldPosition(worldCamera);
        dragPreviewInstance.transform.position = worldPosition;
        UpdatePreviewValidity();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        TowerSlot targetSlot = TowerPlacementValidator.GetTowerSlotUnderMouse(worldCamera, towerSlotLayer);
        if (targetSlot == null)
        {
            Debug.Log($"Tower placement failed for '{towerData.DisplayName}': no TowerSlot found.");
            DestroyPreview();
            return;
        }

        bool placed = targetSlot.TryPlaceTower(towerData);
        if (placed)
        {
            SelectPlacedTower(targetSlot.PlacedTower);
            Debug.Log($"Tower placement succeeded: {towerData.DisplayName}");
        }
        else
        {
            Debug.Log($"Tower placement failed for '{towerData.DisplayName}': TowerSlot rejected placement.");
        }

        DestroyPreview();
    }

    private void SelectPlacedTower(Tower placedTower)
    {
        if (placedTower == null || TowerSelectionManager.Instance == null)
        {
            return;
        }

        TowerSelectionManager.Instance.SelectTower(placedTower);
    }

    private void OnDisable()
    {
        isDragging = false;
        DestroyPreview();
    }

    private void PreparePreview(GameObject preview)
    {
        if (preview == null)
        {
            return;
        }

        dragPreview = preview.GetComponent<TowerDragPreview>();
        if (dragPreview == null)
        {
            dragPreview = preview.AddComponent<TowerDragPreview>();
        }

        dragPreview.DisableColliders();
        dragPreview.SetAlpha(0.5f);
    }

    private void UpdatePreviewValidity()
    {
        if (dragPreview == null)
        {
            return;
        }

        TowerSlot targetSlot = TowerPlacementValidator.GetTowerSlotUnderMouse(worldCamera, towerSlotLayer);
        bool isValid = targetSlot != null && !targetSlot.HasSameTower(towerData) && CanAffordTower();
        dragPreview.SetValid(isValid);
    }

    private bool CanAffordTower()
    {
        return towerData != null && GoldManager.Instance != null && GoldManager.Instance.CanSpend(towerData.Cost);
    }

    private void DestroyPreview()
    {
        if (dragPreviewInstance != null)
        {
            Destroy(dragPreviewInstance);
            dragPreviewInstance = null;
        }

        dragPreview = null;
    }
}
