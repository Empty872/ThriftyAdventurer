using System;
using UnityEngine;

public class GroupSlot : MonoBehaviour
{
    [SerializeField] private Group _group;
    private PlayerUnit _playerUnit;

    public PlayerUnit PlayerUnit
    {
        get => _playerUnit;
        set
        {
            if (_playerUnit is not null)
            {
                _playerUnit.Healthable.OnDied -= Unit_OnDied;
            }

            _playerUnit = value;
            OnUnitChanged?.Invoke(_playerUnit);
            if (_playerUnit is not null)
            {
                _playerUnit.Healthable.OnDied += Unit_OnDied;
                _group.UnitsToGroupSlots[_playerUnit] = this;
            }
        }
    }

    private void Unit_OnDied()
    {
        _group.UnitsToGroupSlots.Remove(_playerUnit);
        PlayerUnit = null;
    }

    public event Action<PlayerUnit> OnUnitChanged;
}