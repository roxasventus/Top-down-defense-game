using UnityEngine;

public class TowerSelectable : MonoBehaviour
{
    private Tower tower;

    private void Awake()
    {
        tower = GetComponent<Tower>();
    }

    // OnMouseDown requires this tower GameObject to have a Collider2D.
    private void OnMouseDown()
    {
        if (tower == null)
        {
            tower = GetComponent<Tower>();
        }

        if (tower == null)
        {
            Debug.LogWarning($"TowerSelectable on '{name}' could not find a Tower component.");
            return;
        }

        if (TowerSelectionManager.Instance == null)
        {
            Debug.LogWarning("TowerSelectionManager.Instance is null. Tower selection was ignored.");
            return;
        }

        TowerSelectionManager.Instance.SelectTower(tower);
    }
}
