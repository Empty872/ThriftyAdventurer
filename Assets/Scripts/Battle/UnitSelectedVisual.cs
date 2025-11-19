using System;
using DefaultNamespace;
using UnityEngine;

public class UnitSelectedVisual : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    private void Start()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged += OnCurrentUnitChanged;
        gameObject.SetActive(_unit == PlayerUnitsController.Instance.CurrentUnit);
        // _unit.Healthable.OnDied += OnDied;
    }

    // private void OnDied()
    // {
    //     PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    //     _unit.Healthable.OnDied -= OnDied;
    // }

    private void OnCurrentUnitChanged(PlayerUnit ondUnit, PlayerUnit newUnit)
    {
        gameObject.SetActive(newUnit == _unit);
    }

    private void OnDestroy()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    }
}