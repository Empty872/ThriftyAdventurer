using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerUnitsController : MonoSingleton<PlayerUnitsController>
    {
        [SerializeField] private Group _group;
        // [SerializeField] private List<PlayerUnit> _playerUnits;
        [SerializeField] private LayerMask _unitLayerMask;
        public Group Group => _group;

        private PlayerUnit _currentUnit;
        public List<PlayerUnit> PlayerUnits => Group.PlayerUnits;
        public PlayerUnit CurrentUnit
        {
            get => _currentUnit;
            set
            {
                var oldUnit = _currentUnit;
                _currentUnit = value;
                if (oldUnit is not null)
                {
                    oldUnit.Healthable.OnDied -= CurrentUnit_OnDied;
                }

                _currentUnit.Healthable.OnDied += CurrentUnit_OnDied;
                OnCurrentUnitChanged?.Invoke(oldUnit, _currentUnit);
            }
        }

        private void CurrentUnit_OnDied()
        {
            if (PlayerUnits.Count > 0)
            {
                CurrentUnit = PlayerUnits.First();
            }
        }

        public event Action<PlayerUnit, PlayerUnit> OnCurrentUnitChanged;

        private void Start()
        {
            if (PlayerUnits.Count == 0)
            {
                throw new Exception($"Place at least one player unit in {PlayerUnits}");
            }

            CurrentUnit = PlayerUnits[0];
        }

        private void Update()
        {
            // TrySelectUnit();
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