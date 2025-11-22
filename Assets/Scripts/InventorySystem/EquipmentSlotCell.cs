using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine;

public class EquipmentSlotCell : SpecialGridCell
{
    [SerializeField] private EquipmentSlotType _equipmentSlotType;
    public EquipmentSlot EquipmentSlot =>
        PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);


    public override BaseItem TryInteract(BaseItem item)
    {
        if (item is null)
        {
            var equippedItem = EquipmentSlot.TryTakeGridItem();
            return equippedItem is null ? null : equippedItem.BaseItem;
        }

        if (!item.TryGetComponent(out EquipmentItem equipmentItem))
        {
            return item;
        }

        var previousEquippedItem = EquipmentSlot.TryInteract(equipmentItem);
        if (previousEquippedItem is null)
        {
            return null;
        }

        previousEquippedItem.transform.SetParent(LevelGrid.Instance.LocationInventoryHideable.transform.root);
        return previousEquippedItem.BaseItem;
    }

    protected override void MouseController_OnSelectedItemChanged(BaseItem item)
    {
        if (item is null)
        {
            Highlight(HighlightType.Neutral);
            return;
        }

        if (!item.TryGetComponent(out EquipmentItem equipmentItem))
        {
            return;
        }

        var equipmentType = Equipment.GetEquipmentType(_equipmentSlotType);
        if (equipmentItem.EquipmentItemData.EquipmentType == equipmentType)
        {
            if (GetEquipmentSlot().BlockedBy is not null)
            {
                Highlight(HighlightType.Blocked);
            }
            else
            {
                Highlight(HighlightType.CanBeEquipped);
            }
        }

        else if (equipmentItem.EquipmentItemData.ExtraSlots.Contains(_equipmentSlotType))
        {
            Highlight(HighlightType.Blocking);
        }
        else
        {
            Highlight(HighlightType.Neutral);
        }
    }

    private EquipmentSlot GetEquipmentSlot() =>
        PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);
}