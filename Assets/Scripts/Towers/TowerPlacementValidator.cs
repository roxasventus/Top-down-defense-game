using UnityEngine;

public static class TowerPlacementValidator
{
    public static TowerSlot GetTowerSlotUnderMouse(Camera camera, LayerMask towerSlotLayer)
    {
        Vector3 worldPosition = GetMouseWorldPosition(camera);
        int layerMask = towerSlotLayer.value == 0 ? Physics2D.DefaultRaycastLayers : towerSlotLayer.value;

        Collider2D hit = Physics2D.OverlapPoint(worldPosition, layerMask);
        if (hit == null)
        {
            return null;
        }

        return hit.GetComponentInParent<TowerSlot>();
    }

    public static Vector3 GetMouseWorldPosition(Camera camera)
    {
        Camera cameraToUse = camera != null ? camera : Camera.main;
        if (cameraToUse == null)
        {
            Debug.LogWarning("Cannot get mouse world position: camera is null.");
            return Vector3.zero;
        }

        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = Mathf.Abs(cameraToUse.transform.position.z);

        Vector3 worldPosition = cameraToUse.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0f;
        return worldPosition;
    }
}
