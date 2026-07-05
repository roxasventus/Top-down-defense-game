using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyData testEnemyData;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private CoreBase coreBase;
    [SerializeField] private Transform enemyParent;
    [SerializeField] private bool spawnOnStart = false;
    [SerializeField] private KeyCode testSpawnKey = KeyCode.E;

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnEnemy(testEnemyData);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(testSpawnKey))
        {
            SpawnEnemy(testEnemyData);
        }
    }

    public Enemy SpawnEnemy(EnemyData enemyData)
    {
        if (enemyData == null)
        {
            Debug.LogError("Enemy spawn failed: EnemyData is null.");
            return null;
        }

        if (enemyData.EnemyPrefab == null)
        {
            Debug.LogError($"Enemy spawn failed for '{enemyData.DisplayName}': enemy prefab is null.");
            return null;
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError($"Enemy spawn failed for '{enemyData.DisplayName}': waypoints are missing.");
            return null;
        }

        if (waypoints[0] == null)
        {
            Debug.LogError($"Enemy spawn failed for '{enemyData.DisplayName}': first waypoint is null.");
            return null;
        }

        GameObject enemyObject = Instantiate(
            enemyData.EnemyPrefab,
            waypoints[0].position,
            Quaternion.identity,
            enemyParent);

        if (enemyObject == null)
        {
            Debug.LogError($"Enemy spawn failed for '{enemyData.DisplayName}': Instantiate returned null.");
            return null;
        }

        Enemy enemy = enemyObject.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogError($"Enemy spawn failed for '{enemyData.DisplayName}': prefab has no Enemy component.");
            Destroy(enemyObject);
            return null;
        }

        enemy.Initialize(enemyData, waypoints, coreBase);
        Debug.Log($"Enemy spawned: {enemyData.DisplayName}");
        return enemy;
    }

    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
    }

    public void SetCoreBase(CoreBase newCoreBase)
    {
        coreBase = newCoreBase;
    }
}
