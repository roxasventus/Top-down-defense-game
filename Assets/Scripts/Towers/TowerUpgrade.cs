using System;
using UnityEngine;

public class TowerUpgrade : MonoBehaviour
{
    [SerializeField] private int maxLevel = 3;

    private TowerData towerData;
    private int currentLevel = 1;
    private int currentDamage;
    private float currentAttackCooldown;
    private float currentAttackRange;

    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;
    public bool IsMaxLevel => currentLevel >= maxLevel;
    public int CurrentDamage => currentDamage;
    public float CurrentAttackCooldown => currentAttackCooldown;
    public float CurrentAttackRange => currentAttackRange;

    public event Action<TowerUpgrade> OnUpgraded;

    public void Initialize(TowerData data)
    {
        if (data == null)
        {
            Debug.LogError("TowerUpgrade initialization failed: TowerData is null.");
            return;
        }

        towerData = data;
        maxLevel = Mathf.Max(maxLevel, 1);
        currentLevel = 1;
        currentDamage = Mathf.Max(data.Damage, 1);
        currentAttackCooldown = Mathf.Max(data.AttackCooldown, 0.1f);
        currentAttackRange = Mathf.Max(data.AttackRange, 0f);

        ApplyStatsToComponents();
        Debug.Log($"TowerUpgrade initialized: {towerData.DisplayName}");
    }

    public int GetNextUpgradeCost()
    {
        if (towerData == null || IsMaxLevel)
        {
            return 0;
        }

        if (currentLevel == 1)
        {
            return Mathf.Max(towerData.UpgradeCost, 0);
        }

        if (currentLevel == 2)
        {
            return Mathf.RoundToInt(Mathf.Max(towerData.UpgradeCost, 0) * 1.5f);
        }

        return 0;
    }

    public bool CanUpgrade()
    {
        if (towerData == null || IsMaxLevel || GoldManager.Instance == null)
        {
            return false;
        }

        return GoldManager.Instance.CanSpend(GetNextUpgradeCost());
    }

    public bool TryUpgrade()
    {
        if (!CanUpgrade())
        {
            return false;
        }

        int upgradeCost = GetNextUpgradeCost();
        if (GoldManager.Instance == null || !GoldManager.Instance.SpendGold(upgradeCost))
        {
            return false;
        }

        currentLevel++;
        RecalculateStats();
        ApplyStatsToComponents();
        OnUpgraded?.Invoke(this);

        Debug.Log($"Tower upgraded: {name}, Level {currentLevel}");
        return true;
    }

    private void RecalculateStats()
    {
        if (towerData == null)
        {
            return;
        }

        float damageMultiplier = 1f;
        float rangeMultiplier = 1f;
        float cooldownMultiplier = 1f;

        if (currentLevel == 2)
        {
            damageMultiplier = 1.3f;
            rangeMultiplier = 1.1f;
        }
        else if (currentLevel >= 3)
        {
            damageMultiplier = 1.6f;
            rangeMultiplier = 1.2f;
            cooldownMultiplier = 0.85f;
        }

        currentDamage = Mathf.Max(Mathf.RoundToInt(towerData.Damage * damageMultiplier), 1);
        currentAttackRange = Mathf.Max(towerData.AttackRange * rangeMultiplier, 0f);
        currentAttackCooldown = Mathf.Max(towerData.AttackCooldown * cooldownMultiplier, 0.1f);
    }

    private void ApplyStatsToComponents()
    {
        TowerAttack towerAttack = GetComponent<TowerAttack>();
        if (towerAttack != null)
        {
            towerAttack.SetStats(currentDamage, currentAttackCooldown);
        }

        TowerTargeting towerTargeting = GetComponent<TowerTargeting>();
        if (towerTargeting != null)
        {
            towerTargeting.SetAttackRange(currentAttackRange);
        }
    }
}
