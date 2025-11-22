using System;
using DefaultNamespace.Battle;
using Saves;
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
        PlayerUnit = null;
    }

    public event Action<PlayerUnit> OnUnitChanged;

    public void RestoreSave(PlayerUnitSave playerUnitSave)
    {
        if (playerUnitSave.IsNull())
        {
            if (PlayerUnit is not null)
            {
                _group.RemoveUnit(PlayerUnit);
                // _group.UnitsToGroupSlots[PlayerUnit] = null;
                // _group.UnitsToGroupSlots.Remove(PlayerUnit);
                // _group.PlayerUnits.Remove(PlayerUnit);
                Destroy(PlayerUnit.gameObject);
                PlayerUnit = null;
            }
        }
        else
        {
            if (PlayerUnit is null)
            {
                PlayerUnit = PlayerUnitFactory.Instance.Create();
                _group.AddUnit(PlayerUnit, this);
                // _group.UnitsToGroupSlots[PlayerUnit] = this;
                // _group.PlayerUnits.Add(PlayerUnit);
                PlayerUnit.transform.position = transform.position;
                // PlayerUnit
            }

            PlayerUnit.RestoreSave(playerUnitSave);
        }
    }
}