using System;
using UnityEngine;

public class CoreBase : MonoBehaviour
{
    [SerializeField] private int maxHp = 20;
    [SerializeField] private bool debugInvincible;

    private int currentHp;
    private bool isDestroyed;
    private bool isInitialized;

    public event Action<int, int> OnHpChanged;

    public int CurrentHp => isInitialized ? currentHp : MaxHp;
    public int MaxHp => Mathf.Max(maxHp, 1);
    public float HpRatio => MaxHp <= 0 ? 0f : Mathf.Clamp01((float)CurrentHp / MaxHp);
    public bool DebugInvincible => debugInvincible;

    private void Awake()
    {
        if (maxHp <= 0)
        {
            Debug.LogWarning("Core maxHp must be greater than 0. Resetting maxHp to 1.");
            maxHp = 1;
        }

        currentHp = maxHp;
        isDestroyed = false;
        isInitialized = true;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || isDestroyed || debugInvincible)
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
        if (isDestroyed)
        {
            return;
        }

        isDestroyed = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            Debug.LogWarning("Core was destroyed, but GameManager.Instance is null.");
        }
    }
}
