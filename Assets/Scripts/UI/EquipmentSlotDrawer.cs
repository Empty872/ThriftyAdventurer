using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlotDrawer : MonoBehaviour
{
    [SerializeField] private EquipmentSlotType _equipmentSlotType;
    [SerializeField] private Image _gridCell;
    [SerializeField] private Image _itemImage;

    private void Start()
    {
        _itemImage.preserveAspect = true;
    }

    private void OnEnable()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged += OnCurrentUnitChanged;
        if (PlayerUnitsController.Instance.CurrentUnit is not null)
        {
            PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType).OnItemChanged -=
                OnItemChanged;

            // PlayerUnitsController.Instance.CurrentUnit.Equipment.OnEquipmentChanged += OnEquipmentChanged;
        }
    }

    private void OnDisable()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    }

    private void OnCurrentUnitChanged(PlayerUnit oldUnit, PlayerUnit newUnit)
    {
        if (oldUnit is not null)
        {
            oldUnit.Equipment.GetEquipmentSlot(_equipmentSlotType).OnItemChanged -= OnItemChanged;
        }

        newUnit.Equipment.GetEquipmentSlot(_equipmentSlotType).OnItemChanged += OnItemChanged;
        UpdateVisual(newUnit.Equipment.GetEquipmentSlot(_equipmentSlotType).Item);
    }

    private void OnItemChanged(EquipmentSlot equipmentSlot, Item oldItem, Item newItem)
    {
        UpdateVisual(newItem);
    }


    private void UpdateVisual(Item item)
    {
        if (item is null)
        {
            _itemImage.enabled = false;
            _gridCell.color = DataHolder.Instance.GetGridColor(GridCellState.Free);
        }
        else
        {
            _itemImage.enabled = true;
            _itemImage.sprite = item.ItemData.Image;
            _gridCell.color = DataHolder.Instance.GetGridItemColor(item.Level);
        }
    }
}