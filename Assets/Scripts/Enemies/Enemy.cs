using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyData enemyData;
    private bool isInitialized;

    public EnemyData Data => enemyData;
    public bool IsInitialized => isInitialized;

    public void Initialize(EnemyData data, Transform[] waypoints, CoreBase coreBase)
    {
        if (data == null)
        {
            Debug.LogError("Enemy initialization failed: EnemyData is null.");
            return;
        }

        enemyData = data;

        if (!string.IsNullOrEmpty(data.DisplayName))
        {
            name = data.DisplayName;
        }

        EnemyHealth enemyHealth = GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.Initialize(data);
        }
        else
        {
            Debug.LogWarning($"Enemy '{name}' has no EnemyHealth component.");
        }

        EnemyMovement enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.Initialize(data, waypoints, coreBase);
        }
        else
        {
            Debug.LogWarning($"Enemy '{name}' has no EnemyMovement component.");
        }

        isInitialized = true;
        Debug.Log($"Enemy initialized: {name}");
    }
}
