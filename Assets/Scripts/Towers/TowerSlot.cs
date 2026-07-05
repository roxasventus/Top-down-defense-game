using UnityEngine;

public class TowerSlot : MonoBehaviour
{
    private bool isOccupied;
    private Tower placedTower;

    public bool IsOccupied => isOccupied;
    public Tower PlacedTower => placedTower;

    public bool CanPlaceTower()
    {
        return true;
    }

    public bool CanPlaceTower(TowerData towerData)
    {
        if (towerData == null || towerData.TowerPrefab == null || towerData.TowerPrefab.GetComponent<Tower>() == null)
        {
            return false;
        }

        GoldManager goldManager = GoldManager.Instance;
        return goldManager != null && goldManager.CanSpend(towerData.Cost);
    }

    public bool HasSameTower(TowerData towerData)
    {
        return placedTower != null && placedTower.Data == towerData;
    }

    public bool TryPlaceTower(TowerData towerData)
    {
        if (towerData == null)
        {
            Debug.LogWarning("Cannot place tower: TowerData is null.");
            return false;
        }

        if (HasSameTower(towerData))
        {
            Debug.Log($"이미 같은 타워가 설치되어 있습니다: '{towerData.DisplayName}' on slot '{name}'.");
            return false;
        }

        GoldManager goldManager = GoldManager.Instance;
        if (goldManager == null)
        {
            Debug.LogWarning("Cannot place tower: GoldManager.Instance is null.");
            return false;
        }

        if (!goldManager.CanSpend(towerData.Cost))
        {
            Debug.Log($"Cannot place tower '{towerData.DisplayName}': not enough gold.");
            return false;
        }

        GameObject towerPrefab = towerData.TowerPrefab;
        if (towerPrefab == null)
        {
            Debug.LogWarning($"Cannot place tower '{towerData.DisplayName}': tower prefab is null.");
            return false;
        }

        if (towerPrefab.GetComponent<Tower>() == null)
        {
            Debug.LogWarning($"Cannot place tower '{towerData.DisplayName}': tower prefab does not have a Tower component.");
            return false;
        }

        if (!goldManager.SpendGold(towerData.Cost))
        {
            Debug.LogWarning($"Cannot place tower '{towerData.DisplayName}': failed to spend gold.");
            return false;
        }

        bool isReplacing = placedTower != null;
        string previousTowerName = isReplacing ? placedTower.name : string.Empty;
        if (placedTower != null)
        {
            Destroy(placedTower.gameObject);
            placedTower = null;
        }

        GameObject towerObject = Instantiate(towerPrefab, transform.position, transform.rotation);
        placedTower = towerObject != null ? towerObject.GetComponent<Tower>() : null;

        if (placedTower != null)
        {
            placedTower.Initialize(towerData, this);
        }
        else
        {
            Debug.LogWarning($"Placed tower prefab for '{towerData.DisplayName}' does not have a Tower component.");
            if (towerObject != null)
            {
                Destroy(towerObject);
            }
        }

        isOccupied = placedTower != null;

        if (!isOccupied)
        {
            return false;
        }

        if (isReplacing)
        {
            Debug.Log($"Tower '{previousTowerName}' was replaced with '{towerData.DisplayName}' on slot '{name}'.");
        }
        else
        {
            Debug.Log($"Tower '{towerData.DisplayName}' placed on slot '{name}'.");
        }

        return true;
    }

    public void ClearSlot()
    {
        if (placedTower != null)
        {
            Destroy(placedTower.gameObject);
        }

        placedTower = null;
        isOccupied = false;
        Debug.Log($"Tower slot '{name}' cleared.");
    }
}
