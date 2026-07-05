using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameState currentState = GameState.Ready;

    public event Action<GameState> OnGameStateChanged;

    public GameState CurrentState => currentState;
    public bool IsPlaying => currentState == GameState.Playing;
    public bool IsGameOver => currentState == GameState.GameOver;
    public bool IsVictory => currentState == GameState.Victory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Duplicate GameManager detected. Destroying the new instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetState(GameState newState)
    {
        currentState = newState;

        Debug.Log($"Game State Changed: {currentState}");
        OnGameStateChanged?.Invoke(currentState);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SetState(GameState.Ready);
    }

    public void WinGame()
    {
        SetState(GameState.Victory);
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        SetState(GameState.GameOver);
        Time.timeScale = 0f;
    }
}
