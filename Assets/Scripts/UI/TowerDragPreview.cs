using UnityEngine;

public class TowerDragPreview : MonoBehaviour
{
    private const float DefaultPreviewAlpha = 0.5f;

    private SpriteRenderer[] spriteRenderers;

    private void Awake()
    {
        CacheSpriteRenderers();
        DisableColliders();
        SetAlpha(DefaultPreviewAlpha);
    }

    public void SetValid(bool isValid)
    {
        Color tintColor = isValid
            ? new Color(0.35f, 1f, 0.45f, DefaultPreviewAlpha)
            : new Color(1f, 0.25f, 0.25f, DefaultPreviewAlpha);

        ApplyColor(tintColor);
    }

    public void SetAlpha(float alpha)
    {
        alpha = Mathf.Clamp01(alpha);

        if (spriteRenderers == null)
        {
            CacheSpriteRenderers();
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer == null)
            {
                continue;
            }

            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    public void DisableColliders()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D collider in colliders)
        {
            if (collider != null)
            {
                collider.enabled = false;
            }
        }
    }

    private void CacheSpriteRenderers()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    private void ApplyColor(Color color)
    {
        if (spriteRenderers == null)
        {
            CacheSpriteRenderers();
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = color;
            }
        }
    }
}
