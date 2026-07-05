using TMPro;
using UnityEngine;

public class TowerTooltipUI : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private RectTransform rootRectTransform;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Vector2 screenOffset = new Vector2(20f, 20f);

    private Canvas parentCanvas;
    private bool isInitialized;
    private bool hasShown;

    private void Awake()
    {
        Initialize();
    }

    private void Start()
    {
        if (!hasShown)
        {
            Hide();
        }
    }

    private void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        parentCanvas = GetComponentInParent<Canvas>();

        if (rootPanel == null)
        {
            rootPanel = gameObject;
        }

        if (rootRectTransform == null && rootPanel != null)
        {
            rootRectTransform = rootPanel.GetComponent<RectTransform>();
        }

        isInitialized = true;
    }

    public void Show(TowerData data, Vector2 screenPosition)
    {
        Initialize();

        if (data == null)
        {
            Hide();
            return;
        }

        hasShown = true;

        if (rootPanel != null)
        {
            rootPanel.SetActive(true);
        }

        if (titleText != null)
        {
            titleText.text = string.IsNullOrWhiteSpace(data.TooltipTitle) ? data.DisplayName : data.TooltipTitle;
        }

        if (descriptionText != null)
        {
            descriptionText.text = data.TooltipDescription ?? string.Empty;
        }

        SetPosition(screenPosition);
    }

    public void Hide()
    {
        Initialize();
        hasShown = false;

        if (rootPanel != null)
        {
            rootPanel.SetActive(false);
        }
    }

    public void SetPosition(Vector2 screenPosition)
    {
        Initialize();

        if (rootRectTransform == null)
        {
            return;
        }

        Vector2 clampedPosition = ClampToScreen(screenPosition + screenOffset);

        if (parentCanvas == null || parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            rootRectTransform.position = clampedPosition;
            return;
        }

        RectTransform parentRectTransform = rootRectTransform.parent as RectTransform;
        if (parentRectTransform == null)
        {
            rootRectTransform.position = clampedPosition;
            return;
        }

        Camera canvasCamera = parentCanvas.worldCamera;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRectTransform,
            clampedPosition,
            canvasCamera,
            out Vector2 localPoint))
        {
            rootRectTransform.anchoredPosition = localPoint;
        }
    }

    private Vector2 ClampToScreen(Vector2 screenPosition)
    {
        if (rootRectTransform == null)
        {
            return screenPosition;
        }

        Rect rect = rootRectTransform.rect;
        Vector2 pivot = rootRectTransform.pivot;
        Vector3 scale = rootRectTransform.lossyScale;

        float width = Mathf.Abs(rect.width * scale.x);
        float height = Mathf.Abs(rect.height * scale.y);

        float minX = width * pivot.x;
        float maxX = Screen.width - width * (1f - pivot.x);
        float minY = height * pivot.y;
        float maxY = Screen.height - height * (1f - pivot.y);

        if (maxX < minX)
        {
            minX = 0f;
            maxX = Screen.width;
        }

        if (maxY < minY)
        {
            minY = 0f;
            maxY = Screen.height;
        }

        return new Vector2(
            Mathf.Clamp(screenPosition.x, minX, maxX),
            Mathf.Clamp(screenPosition.y, minY, maxY));
    }
}
