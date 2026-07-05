using System;
using UnityEngine;

public class EnemyLifecycleNotifier : MonoBehaviour
{
    private Enemy enemy;
    private bool hasNotified;

    public event Action<Enemy> OnRemoved;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    public void Initialize(Enemy targetEnemy)
    {
        enemy = targetEnemy;
        hasNotified = false;
    }

    public void NotifyRemoved()
    {
        if (hasNotified)
        {
            return;
        }

        hasNotified = true;

        if (enemy == null)
        {
            enemy = GetComponent<Enemy>();
        }

        OnRemoved?.Invoke(enemy);
    }

    private void OnDestroy()
    {
        NotifyRemoved();
    }
}
