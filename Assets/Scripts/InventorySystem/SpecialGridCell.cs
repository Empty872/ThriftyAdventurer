using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine;

public class SpecialGridCell : MonoBehaviour
{
    [SerializeField] private EquipmentSlotType _equipmentSlotType;
    [SerializeField] private RectTransform _gridCell;

    public float CellHeight => _gridCell.sizeDelta.y;
    public float CellWidth =>  _gridCell.sizeDelta.x;
    public EquipmentSlot EquipmentSlot =>
        PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);
    
    public Vector2 StartPoint => (Vector2)transform.position - new Vector2(CellWidth, CellHeight) / 2;
    public Vector2 EndPoint => (Vector2)transform.position + new Vector2(CellWidth, CellHeight) / 2;

    public Item TryInteract(Item item) => EquipmentSlot.TryInteract(item);
}