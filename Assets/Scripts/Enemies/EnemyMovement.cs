using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float arriveDistance = 0.05f;

    private EnemyData enemyData;
    private EnemyStatus enemyStatus;
    private Transform[] waypoints;
    private CoreBase coreBase;
    private int currentWaypointIndex;
    private bool isMoving;

    public EnemyData Data => enemyData;
    public Transform[] Waypoints => waypoints;
    public CoreBase CoreBase => coreBase;
    public bool IsInitialized => enemyData != null;

    public void Initialize(EnemyData data, Transform[] path, CoreBase targetCore)
    {
        if (data == null)
        {
            Debug.LogError("EnemyMovement initialization failed: EnemyData is null.");
            return;
        }

        if (path == null || path.Length == 0)
        {
            Debug.LogError($"EnemyMovement initialization failed for '{data.DisplayName}': waypoints are missing.");
            return;
        }

        if (path[0] == null)
        {
            Debug.LogError($"EnemyMovement initialization failed for '{data.DisplayName}': first waypoint is null.");
            return;
        }

        enemyData = data;
        enemyStatus = GetComponent<EnemyStatus>();
        waypoints = path;
        coreBase = targetCore;
        currentWaypointIndex = 0;
        transform.position = waypoints[0].position;
        isMoving = true;

        if (coreBase == null)
        {
            Debug.LogWarning($"EnemyMovement initialized for '{data.DisplayName}', but CoreBase is null. Enemy can move, but cannot damage the core.");
        }

        Debug.Log($"EnemyMovement initialized: {data.DisplayName}");
    }

    private void Update()
    {
        if (!isMoving || enemyData == null || waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        if (ShouldPauseForGameEnd())
        {
            return;
        }

        MoveToCurrentWaypoint();
    }

    private bool ShouldPauseForGameEnd()
    {
        if (GameManager.Instance == null)
        {
            return false;
        }

        GameState state = GameManager.Instance.CurrentState;
        return state == GameState.GameOver || state == GameState.Victory;
    }

    private void MoveToCurrentWaypoint()
    {
        if (currentWaypointIndex >= waypoints.Length)
        {
            ReachCore();
            return;
        }

        Transform targetWaypoint = waypoints[currentWaypointIndex];
        if (targetWaypoint == null)
        {
            Debug.LogWarning($"EnemyMovement '{name}' found a null waypoint. Skipping to next waypoint.");
            currentWaypointIndex++;
            return;
        }

        Vector3 targetPosition = targetWaypoint.position;
        Vector3 currentPosition = transform.position;
        Vector3 direction = targetPosition - currentPosition;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.right = direction.normalized;
        }

        transform.position = Vector3.MoveTowards(
            currentPosition,
            targetPosition,
            GetCurrentMoveSpeed() * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= arriveDistance)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= waypoints.Length)
            {
                ReachCore();
            }
        }
    }

    private float GetCurrentMoveSpeed()
    {
        float statusMultiplier = enemyStatus != null ? enemyStatus.SpeedMultiplier : 1f;
        float finalSpeed = enemyData.MoveSpeed * statusMultiplier;
        return finalSpeed;
    }

    private void ReachCore()
    {
        if (!isMoving)
        {
            return;
        }

        isMoving = false;

        int damage = enemyData != null ? enemyData.CoreDamage : 0;
        if (coreBase != null)
        {
            coreBase.TakeDamage(damage);
        }

        Debug.Log($"Enemy '{name}' reached the core. Damage: {damage}");
        Destroy(gameObject);
    }
}
