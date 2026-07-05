using System;
using UnityEngine;

public class TowerSelectionManager : MonoBehaviour
{
    public static TowerSelectionManager Instance { get; private set; }

    private Tower selectedTower;

    public Tower SelectedTower => selectedTower;

    public event Action<Tower> OnTowerSelected;
    public event Action OnTowerDeselected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Duplicate TowerSelectionManager detected. Destroying the new instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            DeselectTower();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SelectTower(Tower tower)
    {
        if (tower == null)
        {
            DeselectTower();
            return;
        }

        selectedTower = tower;
        OnTowerSelected?.Invoke(tower);
        Debug.Log($"Tower selected: {tower.name}");
    }

    public void DeselectTower()
    {
        selectedTower = null;
        OnTowerDeselected?.Invoke();
    }
}
