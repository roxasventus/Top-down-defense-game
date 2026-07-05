using System;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance { get; private set; }

    [SerializeField] private int startingGold = 150;

    private int currentGold;

    public event Action<int> OnGoldChanged;

    public int CurrentGold => currentGold;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Duplicate GoldManager detected. Destroying the new instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        InitializeGold();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool CanSpend(int amount)
    {
        return amount > 0 && currentGold >= amount;
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning($"Cannot spend invalid gold amount: {amount}");
            return false;
        }

        if (!CanSpend(amount))
        {
            Debug.Log($"Not enough gold. Current: {currentGold}, Required: {amount}");
            return false;
        }

        currentGold -= amount;
        Debug.Log($"Spent {amount} gold. Current gold: {currentGold}");
        NotifyGoldChanged();
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentGold += amount;
        Debug.Log($"Added {amount} gold. Current gold: {currentGold}");
        NotifyGoldChanged();
    }

    private void InitializeGold()
    {
        currentGold = Mathf.Max(startingGold, 0);
        Debug.Log($"Gold initialized: {currentGold}");
        NotifyGoldChanged();
    }

    private void NotifyGoldChanged()
    {
        OnGoldChanged?.Invoke(currentGold);
    }
}
