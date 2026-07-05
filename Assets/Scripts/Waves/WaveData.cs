using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "ScriptableObject/Wave Data")]
public class WaveData : ScriptableObject
{
    private static readonly WaveEntry[] EmptyEntries = new WaveEntry[0];

    [SerializeField] private string waveId;
    [SerializeField] private string displayName;
    [SerializeField] private WaveEntry[] entries;
    [SerializeField] private float delayBeforeWave = 0.5f;

    public string WaveId => waveId;
    public string DisplayName => displayName;
    public WaveEntry[] Entries => entries ?? EmptyEntries;
    public float DelayBeforeWave => delayBeforeWave;

    private void OnValidate()
    {
        delayBeforeWave = Mathf.Max(delayBeforeWave, 0f);

        if (entries == null)
        {
            return;
        }

        foreach (WaveEntry entry in entries)
        {
            entry?.Validate();
        }
    }
}
