using System.Collections.Generic;
using UnityEngine;

public enum ProjectileEffectType
{
    Single,
    Area,
    Slow
}

public class Projectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float hitDistance = 0.1f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private ProjectileEffectType effectType = ProjectileEffectType.Single;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float areaRadius = 1.2f;
    [SerializeField] private float slowMultiplier = 0.5f;
    [SerializeField] private float slowDuration = 2f;
    [SerializeField] private GameObject hitEffectPrefab;

    private EnemyHealth target;
    private int damage;
    private bool isInitialized;

    public void Initialize(EnemyHealth targetEnemy, int projectileDamage)
    {
        if (targetEnemy == null)
        {
            Destroy(gameObject);
            return;
        }

        target = targetEnemy;
        damage = Mathf.Max(projectileDamage, 1);
        isInitialized = true;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (!isInitialized)
        {
            return;
        }

        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        MoveTowardTarget();
    }

    private void MoveTowardTarget()
    {
        Vector3 targetPosition = target.transform.position;
        Vector3 currentPosition = transform.position;
        Vector3 direction = targetPosition - currentPosition;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.right = direction.normalized;
        }

        transform.position = Vector3.MoveTowards(
            currentPosition,
            targetPosition,
            moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= hitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        switch (effectType)
        {
            case ProjectileEffectType.Area:
                ApplyAreaDamage();
                break;
            case ProjectileEffectType.Slow:
                ApplySlowDamage();
                break;
            default:
                ApplySingleDamage();
                break;
        }

        Debug.Log($"Projectile hit. Type: {effectType}, Damage: {damage}");
        Destroy(gameObject);
    }

    private void ApplySingleDamage()
    {
        DamageTarget(target);
    }

    private void ApplyAreaDamage()
    {
        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();
        int layerMask = enemyLayer.value == 0 ? Physics2D.DefaultRaycastLayers : enemyLayer.value;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, areaRadius, layerMask);

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
            {
                continue;
            }

            EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null || enemyHealth.IsDead || !damagedEnemies.Add(enemyHealth))
            {
                continue;
            }

            DamageTarget(enemyHealth);
        }

        if (damagedEnemies.Count == 0)
        {
            DamageTarget(target);
        }
    }

    private void ApplySlowDamage()
    {
        EnemyHealth slowTarget = target;
        if (!DamageTarget(slowTarget))
        {
            return;
        }

        EnemyStatus enemyStatus = slowTarget.GetComponent<EnemyStatus>();
        if (enemyStatus != null)
        {
            enemyStatus.ApplySlow(slowMultiplier, slowDuration);
        }
    }

    private bool DamageTarget(EnemyHealth enemyHealth)
    {
        if (enemyHealth == null || enemyHealth.IsDead)
        {
            return false;
        }

        enemyHealth.TakeDamage(damage);
        SpawnHitEffect(enemyHealth);
        return true;
    }

    private void SpawnHitEffect(EnemyHealth enemyHealth)
    {
        if (hitEffectPrefab == null || enemyHealth == null)
        {
            return;
        }

        Transform enemyTransform = enemyHealth.transform;
        GameObject hitEffect = Instantiate(hitEffectPrefab, enemyTransform);
        hitEffect.transform.localPosition = Vector3.zero;
        hitEffect.transform.localRotation = Quaternion.identity;
    }

    private void OnDrawGizmosSelected()
    {
        if (effectType != ProjectileEffectType.Area)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, areaRadius);
    }
}
