using System;
using UnityEngine;

public class GroupSlot : MonoBehaviour
{
    [SerializeField] private Group _group;
    [SerializeField] private PlayerUnit _playerUnit;

    public PlayerUnit PlayerUnit
    {
        get => _playerUnit;
        set
        {
            _playerUnit = value;
            OnUnitChanged?.Invoke(_playerUnit);
            if (_playerUnit is not null)
            {
                _group.UnitsToGroupSlots[_playerUnit] = this;
            }
        }
    }
    public event Action<PlayerUnit> OnUnitChanged;
}