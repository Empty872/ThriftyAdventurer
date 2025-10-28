using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine;

public class SpecialGridCell : MonoBehaviour
{
    [SerializeField] private EquipmentSlotType _equipmentSlotType;
    [SerializeField] private RectTransform _gridCell;
    private RectTransform _rectTransform;

    public float CellHeight => _rectTransform.sizeDelta.y;
    public float CellWidth => _rectTransform.sizeDelta.x;
    public EquipmentSlot EquipmentSlot =>
        PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);

    public Vector2 StartPoint => (Vector2)transform.position - new Vector2(CellWidth, CellHeight) / 2;
    public Vector2 EndPoint => (Vector2)transform.position + new Vector2(CellWidth, CellHeight) / 2;

    public BaseItem TryInteract(BaseItem item)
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
        return previousEquippedItem is null ? null : previousEquippedItem.BaseItem;
    }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
}