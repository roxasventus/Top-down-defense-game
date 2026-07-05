using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private WaveData[] waves;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private bool autoStartFirstWave = false;
    [SerializeField] private float delayBetweenEntries = 0.5f;

    private int currentWaveIndex = -1;
    private bool isWaveRunning;
    private int aliveEnemyCount;
    private Coroutine waveCoroutine;
    private bool hasAllWavesCleared;
    private readonly HashSet<Enemy> aliveEnemies = new HashSet<Enemy>();

    public int CurrentWaveIndex => currentWaveIndex;
    public int CurrentWaveNumber => currentWaveIndex + 1;
    public int TotalWaveCount => waves != null ? waves.Length : 0;
    public bool IsWaveRunning => isWaveRunning;
    public int AliveEnemyCount => aliveEnemyCount;
    public bool HasNextWave => currentWaveIndex + 1 < TotalWaveCount;

    public event Action<int, int> OnWaveChanged;
    public event Action<int> OnAliveEnemyCountChanged;
    public event Action OnWaveStarted;
    public event Action OnWaveCleared;
    public event Action OnAllWavesCleared;

    private void Start()
    {
        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        OnWaveChanged?.Invoke(0, TotalWaveCount);
        OnAliveEnemyCountChanged?.Invoke(aliveEnemyCount);

        if (autoStartFirstWave)
        {
            StartNextWave();
        }
    }

    public void StartNextWave()
    {
        if (isWaveRunning)
        {
            return;
        }

        if (waves == null || waves.Length == 0)
        {
            Debug.LogError("Cannot start wave: waves are missing.");
            return;
        }

        if (!HasNextWave)
        {
            NotifyAllWavesCleared();
            return;
        }

        if (IsGameEnded())
        {
            return;
        }

        currentWaveIndex++;
        waveCoroutine = StartCoroutine(RunWave(waves[currentWaveIndex]));

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Playing);
        }

        OnWaveChanged?.Invoke(CurrentWaveNumber, TotalWaveCount);
    }

    private IEnumerator RunWave(WaveData waveData)
    {
        isWaveRunning = true;
        OnWaveStarted?.Invoke();

        if (waveData == null)
        {
            Debug.LogError("Wave is null. Clearing wave immediately.");
            HandleWaveCleared();
            yield break;
        }

        yield return WaitIfPositive(waveData.DelayBeforeWave);

        WaveEntry[] entries = waveData.Entries;
        if (entries == null)
        {
            Debug.LogWarning($"Wave '{waveData.DisplayName}' has no entries. Clearing wave immediately.");
            HandleWaveCleared();
            yield break;
        }

        for (int entryIndex = 0; entryIndex < entries.Length; entryIndex++)
        {
            if (IsGameEnded())
            {
                yield break;
            }

            WaveEntry entry = entries[entryIndex];
            if (entry == null)
            {
                continue;
            }

            entry.Validate();

            if (entry.EnemyData == null)
            {
                Debug.LogWarning($"Wave '{waveData.DisplayName}' has an entry with null EnemyData.");
                continue;
            }

            for (int i = 0; i < entry.Count; i++)
            {
                if (IsGameEnded())
                {
                    yield break;
                }

                Enemy enemy = enemySpawner != null ? enemySpawner.SpawnEnemy(entry.EnemyData) : null;
                if (enemy != null)
                {
                    RegisterEnemy(enemy);
                }
                else
                {
                    Debug.LogWarning($"Failed to spawn enemy '{entry.EnemyData.DisplayName}'.");
                }

                yield return WaitIfPositive(entry.SpawnInterval);
            }

            if (entryIndex < entries.Length - 1)
            {
                yield return WaitIfPositive(delayBetweenEntries);
            }
        }

        while (aliveEnemyCount > 0)
        {
            if (IsGameEnded())
            {
                yield break;
            }

            yield return null;
        }

        HandleWaveCleared();
    }

    private void RegisterEnemy(Enemy enemy)
    {
        if (ReferenceEquals(enemy, null) || !aliveEnemies.Add(enemy))
        {
            return;
        }

        aliveEnemyCount++;
        OnAliveEnemyCountChanged?.Invoke(aliveEnemyCount);

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnDied += HandleEnemyDied;
        }

        EnemyLifecycleNotifier notifier = enemy.GetComponent<EnemyLifecycleNotifier>();
        if (notifier == null)
        {
            notifier = enemy.gameObject.AddComponent<EnemyLifecycleNotifier>();
        }

        notifier.Initialize(enemy);
        notifier.OnRemoved += HandleEnemyRemovedByNotifier;
    }

    private void HandleEnemyDied(EnemyHealth enemyHealth)
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnDied -= HandleEnemyDied;
        }
    }

    private void HandleEnemyRemovedByNotifier(Enemy enemy)
    {
        HandleEnemyRemoved(enemy);
    }

    private void HandleEnemyRemoved(Enemy enemy)
    {
        if (ReferenceEquals(enemy, null) || !aliveEnemies.Remove(enemy))
        {
            return;
        }

        if (enemy != null)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.OnDied -= HandleEnemyDied;
            }

            EnemyLifecycleNotifier notifier = enemy.GetComponent<EnemyLifecycleNotifier>();
            if (notifier != null)
            {
                notifier.OnRemoved -= HandleEnemyRemovedByNotifier;
            }
        }

        aliveEnemyCount = Mathf.Max(aliveEnemyCount - 1, 0);
        OnAliveEnemyCountChanged?.Invoke(aliveEnemyCount);
    }

    private void HandleWaveCleared()
    {
        isWaveRunning = false;
        waveCoroutine = null;
        OnWaveCleared?.Invoke();

        if (!HasNextWave)
        {
            NotifyAllWavesCleared();
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Ready);
        }
    }

    private void NotifyAllWavesCleared()
    {
        if (hasAllWavesCleared)
        {
            return;
        }

        hasAllWavesCleared = true;
        OnAllWavesCleared?.Invoke();

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Victory)
        {
            GameManager.Instance.WinGame();
        }
    }

    public void StopWave()
    {
        if (waveCoroutine != null)
        {
            StopCoroutine(waveCoroutine);
            waveCoroutine = null;
        }

        isWaveRunning = false;
    }

    private bool IsGameEnded()
    {
        if (GameManager.Instance == null)
        {
            return false;
        }

        GameState state = GameManager.Instance.CurrentState;
        return state == GameState.GameOver || state == GameState.Victory;
    }

    private IEnumerator WaitIfPositive(float seconds)
    {
        if (seconds > 0f)
        {
            yield return new WaitForSeconds(seconds);
        }
    }
}
