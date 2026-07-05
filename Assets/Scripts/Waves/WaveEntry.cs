using UnityEngine;

[System.Serializable]
public class WaveEntry
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private int count = 1;
    [SerializeField] private float spawnInterval = 0.5f;

    public EnemyData EnemyData => enemyData;
    public int Count => count;
    public float SpawnInterval => spawnInterval;

    public void Validate()
    {
        count = Mathf.Max(count, 1);
        spawnInterval = Mathf.Max(spawnInterval, 0f);
    }
}
