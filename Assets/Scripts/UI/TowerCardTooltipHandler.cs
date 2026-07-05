using UnityEngine;
using UnityEngine.EventSystems;

public class TowerCardTooltipHandler : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerMoveHandler,
    IBeginDragHandler,
    IEndDragHandler
{
    [SerializeField] private TowerData towerData;
    [SerializeField] private TowerTooltipUI tooltipUI;
    [SerializeField] private bool followMouse = true;

    private bool isHovering;
    private bool isDragging;

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnDisable()
    {
        isHovering = false;
        isDragging = false;
        HideTooltip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;

        if (!isDragging)
        {
            ShowTooltip(eventData);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        HideTooltip();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!followMouse || !isHovering || isDragging || tooltipUI == null || eventData == null)
        {
            return;
        }

        tooltipUI.SetPosition(eventData.position);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        HideTooltip();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }

    private void ResolveReferences()
    {
        if (tooltipUI == null)
        {
            tooltipUI = GetComponent<TowerTooltipUI>();
        }

        if (tooltipUI == null)
        {
            tooltipUI = GetComponentInParent<TowerTooltipUI>();
        }

        if (tooltipUI == null)
        {
            tooltipUI = GetComponentInChildren<TowerTooltipUI>(true);
        }

        if (towerData == null)
        {
            TowerSelectCardUI cardUI = GetComponent<TowerSelectCardUI>();
            if (cardUI != null)
            {
                towerData = cardUI.Data;
            }
        }

        if (towerData == null)
        {
            Debug.LogWarning($"TowerCardTooltipHandler on '{name}' has no TowerData. Assign it in the Inspector or add TowerSelectCardUI with Data.");
        }

        if (tooltipUI == null)
        {
            Debug.LogWarning($"TowerCardTooltipHandler on '{name}' has no TowerTooltipUI. Assign it in the Inspector.");
        }
    }

    private void ShowTooltip(PointerEventData eventData)
    {
        if (tooltipUI == null || towerData == null)
        {
            ResolveReferences();
        }

        if (tooltipUI == null || towerData == null || eventData == null)
        {
            return;
        }

        tooltipUI.Show(towerData, eventData.position);
    }

    private void HideTooltip()
    {
        if (tooltipUI != null)
        {
            tooltipUI.Hide();
        }
    }
}
