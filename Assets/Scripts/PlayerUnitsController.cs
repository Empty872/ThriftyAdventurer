using System;
using System.Collections.Generic;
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
                Debug.Log("Current Unit changed");
                OnCurrentUnitChanged?.Invoke(oldUnit, _currentUnit);
            }
        }
        public event Action<PlayerUnit, PlayerUnit> OnCurrentUnitChanged;

        protected override void Awake()
        {
            base.Awake();

            if (PlayerUnits.Count == 0)
            {
                throw new Exception($"Place at least one player unit in {PlayerUnits}");
            }

            CurrentUnit = PlayerUnits[0];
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