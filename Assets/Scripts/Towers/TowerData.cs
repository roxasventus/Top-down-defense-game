using UnityEngine;

public enum TowerAttackType
{
    Single,
    Area,
    Slow
}

[CreateAssetMenu(fileName = "TowerData", menuName = "ScriptableObject/Tower Data")]
public class TowerData : ScriptableObject
{
    [SerializeField] private string towerId;
    [SerializeField] private string displayName;
    [SerializeField] private string tooltipTitle;
    [SerializeField, TextArea(3, 8)] private string tooltipDescription;
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private int cost;
    [SerializeField] private int upgradeCost;
    [SerializeField] private float attackRange;
    [SerializeField] private float attackCooldown;
    [SerializeField] private int damage;
    [SerializeField] private TowerAttackType attackType;

    public string TowerId => towerId;
    public string DisplayName => displayName ?? string.Empty;
    public string TooltipTitle => string.IsNullOrWhiteSpace(tooltipTitle) ? DisplayName : tooltipTitle;
    public string TooltipDescription => tooltipDescription ?? string.Empty;
    public Sprite Icon => icon;
    public GameObject TowerPrefab => towerPrefab;
    public int Cost => cost;
    public int UpgradeCost => upgradeCost;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public int Damage => damage;
    public TowerAttackType AttackType => attackType;

    private void OnValidate()
    {
        cost = Mathf.Max(cost, 0);
        upgradeCost = Mathf.Max(upgradeCost, 0);
        attackRange = Mathf.Max(attackRange, 0f);
        attackCooldown = Mathf.Max(attackCooldown, 0f);
        damage = Mathf.Max(damage, 0);
    }
}
