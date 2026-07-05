using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject soundSettingPanel;
    [SerializeField] private string battleSceneName = "BattleScene";
    [SerializeField] private bool closeSettingsOnStart = true;

    public bool IsSettingsOpen => settingsPanel != null && settingsPanel.activeSelf;
    public bool IsSoundSettingsOpen => soundSettingPanel != null && soundSettingPanel.activeSelf;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Duplicate UIManager detected. Destroying the new instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (closeSettingsOnStart)
        {
            CloseSettings();
        }
    }

    private void Update()
    {
        if (!IsBattleScene())
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleEscapeInput();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void ToggleSettings()
    {
        if (IsSoundSettingsOpen)
        {
            CloseSoundSettings();
            return;
        }

        if (settingsPanel == null)
        {
            Debug.LogWarning("UIManager cannot toggle settings: settingsPanel is null.");
            return;
        }

        if (settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        OpenSettings();
    }

    public void OpenSoundSettings()
    {
        if (soundSettingPanel == null)
        {
            Debug.LogWarning("UIManager cannot open sound settings: soundSettingPanel is null.");
            return;
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        soundSettingPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseSoundSettings()
    {
        if (soundSettingPanel != null)
        {
            soundSettingPanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void OpenSettings()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("UIManager cannot open settings: settingsPanel is null.");
            return;
        }

        settingsPanel.SetActive(true);
        if (soundSettingPanel != null)
        {
            soundSettingPanel.SetActive(false);
        }

        Time.timeScale = 0f;
    }

    public void CloseSettings()
    {
        if (settingsPanel == null && soundSettingPanel == null)
        {
            return;
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (soundSettingPanel != null)
        {
            soundSettingPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void HandleEscapeInput()
    {
        if (IsSoundSettingsOpen)
        {
            CloseSoundSettings();
            return;
        }

        ToggleSettings();
    }

    private bool IsBattleScene()
    {
        return SceneManager.GetActiveScene().name == battleSceneName;
    }
}
