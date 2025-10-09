using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerUnitsController : MonoSingleton<PlayerUnitsController>
    {
        [SerializeField] private Group _group;
        [SerializeField] private List<PlayerUnit> _playerUnits;
        [SerializeField] private LayerMask _unitLayerMask;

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

        private void Update()
        {
            TrySelectUnit();
        }

        private void TrySelectUnit()
        {
            if (!InputManager.Instance.IsLeftMouseButtonDownThisFrame())
            {
                return;
            }


            var ray = CameraManager.Instance.MainCamera.ScreenPointToRay(InputManager.Instance
                .GetMouseScreenPosition());

            if (!Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, _unitLayerMask))
            {
                return;
            }

            if (!raycastHit.transform.TryGetComponent(out PlayerUnit unit))
            {
                return;
            }

            if (CurrentUnit == unit)
            {
                return;
            }

            CurrentUnit = unit;
        }
    }
}