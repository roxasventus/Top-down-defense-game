using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameFlowDirector : MonoBehaviour
{
    private const string WaveClearSfxName = "waveclear";
    private const string GameOverSfxName = "gameover";
    private const string GameClearSfxName = "gameclear";

    [Header("Managers")]
    [SerializeField] private WaveManager waveManager;

    [Header("Guide")]
    [SerializeField] private GameObject gameGuidePanel;
    [SerializeField] private Button guideCloseButton;
    [SerializeField] private bool startWithGuide = true;

    [Header("Countdown")]
    [SerializeField] private Image countdownImage;
    [SerializeField] private Sprite count3Sprite;
    [SerializeField] private Sprite count2Sprite;
    [SerializeField] private Sprite count1Sprite;
    [SerializeField] private float countSpriteDuration = 1f;

    [Header("Result Images")]
    [SerializeField] private Image waveSuccessImage;
    [SerializeField] private Image gameClearImage;
    [SerializeField] private Image gameOverImage;
    [SerializeField] private float successDuration = 1.5f;
    [SerializeField] private float clearDuration = 2f;

    private bool isFlowRunning;
    private bool isGameEnded;
    private Coroutine flowCoroutine;
    private bool isSubscribedToWaveManager;
    private bool isSubscribedToGameManager;
    private bool isGuideButtonSubscribed;

    private void Awake()
    {
        SubscribeGuideButton();
    }

    private void OnEnable()
    {
        SubscribeGuideButton();
        SubscribeEvents();
    }

    private void Start()
    {
        SubscribeEvents();
        HidePresentationImages();

        if (gameGuidePanel != null)
        {
            gameGuidePanel.SetActive(startWithGuide);
        }

        if (!startWithGuide)
        {
            BeginFirstCountdown();
        }
    }

    private void Update()
    {
        if (!isGameEnded && GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.GameOver)
        {
            HandleGameOver();
        }
    }

    private void OnDisable()
    {
        UnsubscribeGuideButton();
        UnsubscribeEvents();
    }

    private void SubscribeGuideButton()
    {
        if (guideCloseButton == null || isGuideButtonSubscribed)
        {
            return;
        }

        guideCloseButton.onClick.AddListener(OnGuideClosed);
        isGuideButtonSubscribed = true;
    }

    private void UnsubscribeGuideButton()
    {
        if (guideCloseButton == null || !isGuideButtonSubscribed)
        {
            isGuideButtonSubscribed = false;
            return;
        }

        guideCloseButton.onClick.RemoveListener(OnGuideClosed);
        isGuideButtonSubscribed = false;
    }

    private void SubscribeEvents()
    {
        if (waveManager != null && !isSubscribedToWaveManager)
        {
            waveManager.OnWaveCleared += HandleWaveCleared;
            waveManager.OnAllWavesCleared += HandleAllWavesCleared;
            isSubscribedToWaveManager = true;
        }

        if (GameManager.Instance != null && !isSubscribedToGameManager)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            isSubscribedToGameManager = true;
        }
    }

    private void UnsubscribeEvents()
    {
        if (waveManager != null && isSubscribedToWaveManager)
        {
            waveManager.OnWaveCleared -= HandleWaveCleared;
            waveManager.OnAllWavesCleared -= HandleAllWavesCleared;
            isSubscribedToWaveManager = false;
        }

        if (GameManager.Instance != null && isSubscribedToGameManager)
        {
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            isSubscribedToGameManager = false;
        }
    }

    private void OnGuideClosed()
    {
        if (gameGuidePanel != null)
        {
            gameGuidePanel.SetActive(false);
        }

        BeginFirstCountdown();
    }

    private void BeginFirstCountdown()
    {
        if (isGameEnded || isFlowRunning)
        {
            return;
        }

        StopActiveFlow();
        flowCoroutine = StartCoroutine(StartCountdownThenStartWave());
    }

    private IEnumerator StartCountdownThenStartWave()
    {
        isFlowRunning = true;

        yield return ShowCountdownSprite(count3Sprite);
        yield return ShowCountdownSprite(count2Sprite);
        yield return ShowCountdownSprite(count1Sprite);

        HideImage(countdownImage);
        isFlowRunning = false;
        flowCoroutine = null;

        if (!isGameEnded && waveManager != null)
        {
            waveManager.StartNextWave();
        }
    }

    private IEnumerator ShowCountdownSprite(Sprite sprite)
    {
        if (countdownImage != null)
        {
            countdownImage.sprite = sprite;
            countdownImage.enabled = sprite != null;
            countdownImage.gameObject.SetActive(sprite != null);
        }

        yield return new WaitForSecondsRealtime(Mathf.Max(countSpriteDuration, 0f));
    }

    private void HandleWaveCleared()
    {
        if (isGameEnded)
        {
            return;
        }

        StopActiveFlow();
        if (waveManager == null || waveManager.HasNextWave)
        {
            PlaySfx(WaveClearSfxName);
        }

        flowCoroutine = StartCoroutine(ShowSuccessThenNextCountdown());
    }

    private IEnumerator ShowSuccessThenNextCountdown()
    {
        ShowImage(waveSuccessImage);
        yield return new WaitForSecondsRealtime(Mathf.Max(successDuration, 0f));
        HideImage(waveSuccessImage);

        if (!isGameEnded)
        {
            yield return StartCountdownThenStartWave();
        }
    }

    private void HandleAllWavesCleared()
    {
        if (isGameEnded)
        {
            return;
        }

        isGameEnded = true;
        StopActiveFlow();
        HideAllTransientUI();
        PlaySfx(GameClearSfxName);
        flowCoroutine = StartCoroutine(ShowClearThenWinGame());
    }

    private IEnumerator ShowClearThenWinGame()
    {
        ShowImage(gameClearImage);
        yield return new WaitForSecondsRealtime(Mathf.Max(clearDuration, 0f));
        flowCoroutine = null;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Victory)
        {
            GameManager.Instance.WinGame();
        }
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.GameOver)
        {
            HandleGameOver();
        }
    }

    private void HandleGameOver()
    {
        if (isGameEnded)
        {
            return;
        }

        isGameEnded = true;
        StopActiveFlow();
        HideAllTransientUI();
        HideImage(gameClearImage);
        ShowImage(gameOverImage);
        PlaySfx(GameOverSfxName);
    }

    private void StopActiveFlow()
    {
        if (flowCoroutine != null)
        {
            StopCoroutine(flowCoroutine);
            flowCoroutine = null;
        }

        isFlowRunning = false;
    }

    private void HidePresentationImages()
    {
        HideImage(countdownImage);
        HideImage(waveSuccessImage);
        HideImage(gameClearImage);
        HideImage(gameOverImage);
    }

    private void HideAllTransientUI()
    {
        if (gameGuidePanel != null)
        {
            gameGuidePanel.SetActive(false);
        }

        HideImage(countdownImage);
        HideImage(waveSuccessImage);
    }

    private void ShowImage(Image image)
    {
        if (image == null)
        {
            return;
        }

        image.enabled = true;
        image.gameObject.SetActive(true);
    }

    private void HideImage(Image image)
    {
        if (image == null)
        {
            return;
        }

        image.enabled = false;
        image.gameObject.SetActive(false);
    }

    private void PlaySfx(string soundName)
    {
        if (string.IsNullOrEmpty(soundName) || AudioManager.Instance == null)
        {
            return;
        }

        AudioManager.Instance.SFXTrackChange(soundName);
    }
}
