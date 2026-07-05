using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI coreHpText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private CoreBase coreBase;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private string goldFormat = "Gold: {0}";
    [SerializeField] private string coreHpFormat = "Core HP: {0}/{1}";
    [SerializeField] private string waveFormat = "Wave: {0}/{1}";
    [SerializeField] private string waveReadyText = "Wave: Ready";

    private bool isGoldSubscribed;
    private bool isCoreSubscribed;
    private bool isWaveSubscribed;

    private void Awake()
    {
        ValidateSerializedReferences();
    }

    private void OnEnable()
    {
        ResolveSceneReferences();
        SubscribeEvents();
        RefreshAll();
    }

    private void Start()
    {
        ValidateRuntimeReferences();
        ResolveSceneReferences();
        SubscribeEvents();
        RefreshAll();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void ValidateSerializedReferences()
    {
        if (goldText == null)
        {
            Debug.LogWarning("HUDController goldText is not assigned.");
        }

        if (coreHpText == null)
        {
            Debug.LogWarning("HUDController coreHpText is not assigned.");
        }

        if (waveText == null)
        {
            Debug.LogWarning("HUDController waveText is not assigned.");
        }

        if (coreBase == null)
        {
            coreBase = FindFirstObjectByType<CoreBase>();
            if (coreBase == null)
            {
                Debug.LogWarning("HUDController coreBase is not assigned.");
            }
        }

        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
            if (waveManager == null)
            {
                Debug.LogWarning("HUDController waveManager is not assigned.");
            }
        }
    }

    private void ValidateRuntimeReferences()
    {
        if (GoldManager.Instance == null)
        {
            Debug.LogWarning("HUDController could not find GoldManager.Instance.");
        }
    }

    private void ResolveSceneReferences()
    {
        if (coreBase == null)
        {
            coreBase = FindFirstObjectByType<CoreBase>();
        }

        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
        }
    }

    private void SubscribeEvents()
    {
        if (!isGoldSubscribed && GoldManager.Instance != null)
        {
            GoldManager.Instance.OnGoldChanged += UpdateGoldText;
            isGoldSubscribed = true;
        }

        if (!isCoreSubscribed && coreBase != null)
        {
            coreBase.OnHpChanged += UpdateCoreHpText;
            isCoreSubscribed = true;
        }

        if (!isWaveSubscribed && waveManager != null)
        {
            waveManager.OnWaveChanged += UpdateWaveText;
            isWaveSubscribed = true;
        }
    }

    private void UnsubscribeEvents()
    {
        if (isGoldSubscribed && GoldManager.Instance != null)
        {
            GoldManager.Instance.OnGoldChanged -= UpdateGoldText;
        }

        if (isCoreSubscribed && coreBase != null)
        {
            coreBase.OnHpChanged -= UpdateCoreHpText;
        }

        if (isWaveSubscribed && waveManager != null)
        {
            waveManager.OnWaveChanged -= UpdateWaveText;
        }

        isGoldSubscribed = false;
        isCoreSubscribed = false;
        isWaveSubscribed = false;
    }

    private void RefreshAll()
    {
        if (GoldManager.Instance != null)
        {
            UpdateGoldText(GoldManager.Instance.CurrentGold);
        }

        if (coreBase != null)
        {
            UpdateCoreHpText(coreBase.CurrentHp, coreBase.MaxHp);
        }

        if (waveManager != null)
        {
            UpdateWaveText(waveManager.CurrentWaveNumber, waveManager.TotalWaveCount);
        }
    }

    private void UpdateGoldText(int currentGold)
    {
        if (goldText == null)
        {
            return;
        }

        goldText.text = string.Format(goldFormat, currentGold);
    }

    private void UpdateCoreHpText(int currentHp, int maxHp)
    {
        if (coreHpText == null)
        {
            return;
        }

        coreHpText.text = string.Format(coreHpFormat, currentHp, maxHp);
    }

    private void UpdateWaveText(int currentWaveNumber, int totalWaveCount)
    {
        if (waveText == null)
        {
            return;
        }

        waveText.text = currentWaveNumber <= 0
            ? waveReadyText
            : string.Format(waveFormat, currentWaveNumber, totalWaveCount);
    }
}
