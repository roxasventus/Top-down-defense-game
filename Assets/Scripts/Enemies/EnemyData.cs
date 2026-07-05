using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObject/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [SerializeField] private string enemyId;
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxHp = 1;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private int coreDamage = 1;
    [SerializeField] private int rewardGold;
    [SerializeField] private bool isBoss;

    public string EnemyId => enemyId;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject EnemyPrefab => enemyPrefab;
    public int MaxHp => maxHp;
    public float MoveSpeed => moveSpeed;
    public int CoreDamage => coreDamage;
    public int RewardGold => rewardGold;
    public bool IsBoss => isBoss;

    private void OnValidate()
    {
        maxHp = Mathf.Max(maxHp, 1);
        moveSpeed = Mathf.Max(moveSpeed, 0.1f);
        coreDamage = Mathf.Max(coreDamage, 1);
        rewardGold = Mathf.Max(rewardGold, 0);
    }
}
