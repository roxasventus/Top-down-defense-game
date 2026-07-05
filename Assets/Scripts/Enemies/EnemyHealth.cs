using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private EnemyData enemyData;
    private int currentHp;
    private bool isDead;

    public EnemyData Data => enemyData;
    public int CurrentHp => currentHp;
    public int MaxHp => enemyData != null ? enemyData.MaxHp : 0;
    public float HpRatio => MaxHp <= 0 ? 0f : Mathf.Clamp01((float)currentHp / MaxHp);
    public bool IsDead => isDead;
    public bool IsInitialized => enemyData != null;

    public event Action<EnemyHealth> OnDied;
    public event Action<int, int> OnHpChanged;

    public void Initialize(EnemyData data)
    {
        if (data == null)
        {
            Debug.LogError("EnemyHealth initialization failed: EnemyData is null.");
            return;
        }

        enemyData = data;
        currentHp = data.MaxHp;
        isDead = false;

        OnHpChanged?.Invoke(currentHp, MaxHp);
        Debug.Log($"EnemyHealth initialized: {data.DisplayName}, HP: {currentHp}/{data.MaxHp}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHp = Mathf.Max(currentHp - damage, 0);
        OnHpChanged?.Invoke(currentHp, MaxHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        int rewardGold = enemyData != null ? enemyData.RewardGold : 0;
        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(rewardGold);
        }
        else
        {
            Debug.LogWarning($"Enemy '{name}' died, but GoldManager.Instance is null.");
        }

        OnDied?.Invoke(this);
        Debug.Log($"Enemy '{name}' died. Reward gold: {rewardGold}");
        Destroy(gameObject);
    }
}
