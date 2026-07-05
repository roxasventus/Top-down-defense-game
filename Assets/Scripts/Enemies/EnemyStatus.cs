using System.Collections;
using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    private float speedMultiplier = 1f;
    private Coroutine slowCoroutine;

    public float SpeedMultiplier => speedMultiplier;
    public bool IsSlowed => speedMultiplier < 1f;

    public void ApplySlow(float multiplier, float duration)
    {
        if (duration <= 0f)
        {
            return;
        }

        multiplier = Mathf.Clamp(multiplier, 0.1f, 1f);

        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
        }

        slowCoroutine = StartCoroutine(SlowRoutine(multiplier, duration));
    }

    private IEnumerator SlowRoutine(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        Debug.Log($"Enemy '{name}' slowed. Multiplier: {speedMultiplier}, Duration: {duration}");

        yield return new WaitForSeconds(duration);

        ResetSpeedMultiplier();
        Debug.Log($"Enemy '{name}' slow removed.");
    }

    private void OnDisable()
    {
        ResetSpeedMultiplier();
    }

    private void OnDestroy()
    {
        ResetSpeedMultiplier();
    }

    private void ResetSpeedMultiplier()
    {
        speedMultiplier = 1f;
        slowCoroutine = null;
    }
}
