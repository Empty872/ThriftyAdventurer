using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerUnitsController : MonoSingleton<PlayerUnitsController>
    {
        [SerializeField] private List<PlayerUnit> _playerUnits;
        private PlayerUnit _currentUnit;
        public List<PlayerUnit> PlayerUnits => _playerUnits;
        public PlayerUnit CurrentUnit
        {
            get => _currentUnit;
            set
            {
                var oldUnit = _currentUnit;
                _currentUnit = value;
                OnCurrentUnitChanged?.Invoke(oldUnit, _currentUnit);
            }
        }
        public event Action<PlayerUnit, PlayerUnit> OnCurrentUnitChanged;

        protected override void Awake()
        {
            base.Awake();

            if (_playerUnits.Count == 0)
            {
                throw new Exception($"Place at least one player unit in {_playerUnits}");
            }

            CurrentUnit = _playerUnits[0];
        }
    }
}