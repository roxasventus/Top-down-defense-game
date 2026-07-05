using UnityEngine;

public class TowerTargeting : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float defaultRange;

    private TowerData towerData;
    private float attackRange;

    public float AttackRange => attackRange;

    private void Awake()
    {
        attackRange = Mathf.Max(defaultRange, 0.1f);
    }

    public void SetAttackRange(float newRange)
    {
        attackRange = Mathf.Max(newRange, 0.1f);
        Debug.Log($"TowerTargeting range updated on '{name}'. Range: {attackRange}");
    }

    public void Initialize(TowerData data)
    {
        towerData = data;
        attackRange = towerData != null ? Mathf.Max(towerData.AttackRange, 0.1f) : Mathf.Max(defaultRange, 0.1f);
    }

    public EnemyHealth FindTarget()
    {
        float range = attackRange > 0f ? attackRange : Mathf.Max(defaultRange, 0.1f);
        int layerMask = enemyLayer.value == 0 ? Physics2D.DefaultRaycastLayers : enemyLayer.value;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, layerMask);
        EnemyHealth closestTarget = null;
        float closestDistanceSqr = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
            {
                continue;
            }

            EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null || enemyHealth.IsDead)
            {
                continue;
            }

            float distanceSqr = (enemyHealth.transform.position - transform.position).sqrMagnitude;
            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closestTarget = enemyHealth;
            }
        }

        return closestTarget;
    }

    private void OnDrawGizmosSelected()
    {
        float range = attackRange > 0f ? attackRange : Mathf.Max(defaultRange, 0.1f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
