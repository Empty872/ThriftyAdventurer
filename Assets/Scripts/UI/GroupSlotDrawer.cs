using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class GroupSlotDrawer : MonoBehaviour, IDropHandler
    {
        [SerializeField] private GroupSlot _groupSlot;
        [SerializeField] private Button _button;
        [SerializeField] private UnitIcon _icon;
        [SerializeField] private GameObject _selectedIndicator;
        public GroupSlot GroupSlot => _groupSlot;


        private void Start()
        {
            _icon.Visualize(_groupSlot.PlayerUnit);
            _selectedIndicator.SetActive(PlayerUnitsController.Instance.CurrentUnit == _groupSlot.PlayerUnit);
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
            _groupSlot.OnUnitChanged += GroupSlot_OnUnitChanged;
            PlayerUnitsController.Instance.OnCurrentUnitChanged += PlayerUnitsController_OnCurrentUnitChanged;
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
            _groupSlot.OnUnitChanged -= GroupSlot_OnUnitChanged;
            PlayerUnitsController.Instance.OnCurrentUnitChanged -= PlayerUnitsController_OnCurrentUnitChanged;
        }

        private void PlayerUnitsController_OnCurrentUnitChanged(PlayerUnit oldUnit, PlayerUnit newUnit)
        {
            _selectedIndicator.SetActive(newUnit == _groupSlot.PlayerUnit);
        }

        private void GroupSlot_OnUnitChanged(PlayerUnit unit)
        {
            _icon.Visualize(unit);
            _icon.enabled = unit is not null;
            _selectedIndicator.SetActive(PlayerUnitsController.Instance.CurrentUnit == _groupSlot.PlayerUnit);
        }

        private void OnClick()
        {
            if (_groupSlot.PlayerUnit is null)
            {
                return;
            }

            PlayerUnitsController.Instance.CurrentUnit = _groupSlot.PlayerUnit;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (!GameController.Instance.IsCompletedStage)
            {
                return;
            }

            if (eventData.pointerDrag.TryGetComponent(out UnitIcon unitIcon))
            {
                SwapUnit(unitIcon.GroupSlotDrawer);
                unitIcon.ResetIcon();
            }
        }

        public void SwapUnit(GroupSlotDrawer slotDrawer)
        {
            var newUnit = slotDrawer._groupSlot.PlayerUnit;
            slotDrawer.GroupSlot.PlayerUnit = _groupSlot.PlayerUnit;
            _groupSlot.PlayerUnit = newUnit;
        }
    }
}