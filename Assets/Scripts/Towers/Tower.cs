using UnityEngine;

public class Tower : MonoBehaviour
{
    private TowerData towerData;
    private TowerSlot ownerSlot;
    private TowerUpgrade towerUpgrade;

    public TowerData Data => towerData;
    public TowerSlot OwnerSlot => ownerSlot;
    public TowerUpgrade Upgrade => towerUpgrade;
    public bool IsInitialized => towerData != null;

    public void Initialize(TowerData data, TowerSlot slot)
    {
        if (data == null)
        {
            Debug.LogError("Tower initialization failed: TowerData is null.");
            return;
        }

        towerData = data;
        ownerSlot = slot;

        if (!string.IsNullOrEmpty(data.DisplayName))
        {
            name = data.DisplayName;
        }

        TowerAttack towerAttack = GetComponent<TowerAttack>();
        if (towerAttack != null)
        {
            towerAttack.Initialize(data);
        }

        TowerTargeting towerTargeting = GetComponent<TowerTargeting>();
        if (towerTargeting != null)
        {
            towerTargeting.Initialize(data);
        }

        towerUpgrade = GetComponent<TowerUpgrade>();
        if (towerUpgrade != null)
        {
            towerUpgrade.Initialize(data);
        }

        Debug.Log($"Tower initialized: {name}");
    }
}
