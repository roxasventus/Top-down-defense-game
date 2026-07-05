using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileParent;
    [SerializeField] private bool attackOnlyWhilePlaying = true;
    [SerializeField] private AudioSource fireAudioSource;
    [SerializeField] private string blastSoundName;

    private TowerData towerData;
    private TowerTargeting targeting;
    private float attackCooldown;
    private int damage;
    private float attackTimer;
    private bool isInitialized;

    public TowerData Data => towerData;
    public bool IsInitialized => isInitialized;
    public int CurrentDamage => damage;
    public float CurrentAttackCooldown => attackCooldown;

    public void SetUpgradeStats(int upgradedDamage, float upgradedAttackCooldown)
    {
        SetStats(upgradedDamage, upgradedAttackCooldown);
    }

    public void SetStats(int newDamage, float newAttackCooldown)
    {
        damage = Mathf.Max(newDamage, 1);
        attackCooldown = Mathf.Max(newAttackCooldown, 0.1f);
        attackTimer = Mathf.Min(attackTimer, attackCooldown);

        Debug.Log($"TowerAttack stats updated on '{name}'. Damage: {damage}, Cooldown: {attackCooldown}");
    }

    public void Initialize(TowerData data)
    {
        if (data == null)
        {
            Debug.LogError("TowerAttack initialization failed: TowerData is null.");
            return;
        }

        towerData = data;
        damage = Mathf.Max(data.Damage, 1);
        attackCooldown = Mathf.Max(data.AttackCooldown, 0.1f);
        targeting = GetComponent<TowerTargeting>();

        if (targeting != null)
        {
            targeting.Initialize(data);
        }
        else
        {
            Debug.LogWarning($"TowerAttack on '{name}' has no TowerTargeting component.");
        }

        if (firePoint == null)
        {
            firePoint = transform;
        }

        attackTimer = 0f;
        isInitialized = true;
        Debug.Log($"TowerAttack initialized: {towerData.DisplayName}");
    }

    private void Update()
    {
        if (!isInitialized)
        {
            return;
        }

        if (attackOnlyWhilePlaying && GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        if (targeting == null)
        {
            return;
        }

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f)
        {
            return;
        }

        EnemyHealth target = targeting.FindTarget();

        if (target == null)
        {
            return;
        }

        Fire(target);
        attackTimer = attackCooldown;
    }

    private void Fire(EnemyHealth target)
    {
        if (target == null)
        {
            return;
        }

        if (projectilePrefab == null)
        {
            Debug.LogError($"TowerAttack on '{name}' cannot fire: projectilePrefab is null.");
            return;
        }

        Transform spawnPoint = firePoint != null ? firePoint : transform;
        GameObject projectileObject = Instantiate(
            projectilePrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            projectileParent);

        if (projectileObject == null)
        {
            Debug.LogError($"TowerAttack on '{name}' failed to instantiate projectile.");
            return;
        }

        Projectile projectile = projectileObject.GetComponent<Projectile>();
        if (projectile == null)
        {
            Debug.LogError($"Projectile prefab for tower '{name}' has no Projectile component.");
            Destroy(projectileObject);
            return;
        }

        projectile.Initialize(target, damage);
        PlayBlastSound();
        Debug.Log($"Tower '{name}' fired at '{target.name}'. Damage: {damage}");
    }

    private void PlayBlastSound()
    {
        if (fireAudioSource == null || string.IsNullOrEmpty(blastSoundName) || AudioManager.Instance == null)
        {
            return;
        }

        AudioManager.Instance.SFXTrackChange(fireAudioSource, blastSoundName);
    }
}
