using System;
using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlotDrawer : MonoBehaviour
{
    [SerializeField] private EquipmentSlotType _equipmentSlotType;
    [SerializeField] private Image _gridCell;
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _highlighting;
    [SerializeField] private Image _darkening;

    private void Start()
    {
        _itemImage.preserveAspect = true;
        Highlight(HighlightType.Neutral);
        Darken(false);
    }

    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
        PlayerUnitsController.Instance.OnCurrentUnitChanged += OnCurrentUnitChanged;
        if (PlayerUnitsController.Instance.CurrentUnit is not null)
        {
            GetEquipmentSlot().OnItemChanged +=
                OnItemChanged;
        }
    }

    private void OnDisable()
    {
        MouseController.Instance.OnSelectedItemChanged -= MouseController_OnSelectedItemChanged;
        PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    }

    private void MouseController_OnSelectedItemChanged(BaseItem item)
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


    private void OnCurrentUnitChanged(PlayerUnit oldUnit, PlayerUnit newUnit)
    {
        if (oldUnit is not null)
        {
            var oldEquipmentSlot = newUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);
            oldEquipmentSlot.OnItemChanged -= OnItemChanged;
            oldEquipmentSlot.OnBlocked -= EquipmentSlot_OnBlocked;
        }

        var newEquipmentSlot = newUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);
        newEquipmentSlot.OnItemChanged += OnItemChanged;
        newEquipmentSlot.OnBlocked += EquipmentSlot_OnBlocked;
        UpdateEquipmentSlotVisual(newEquipmentSlot);
    }

    private void EquipmentSlot_OnBlocked(EquipmentSlot equipmentSlot, EquipmentSlot blockingEquipmentSlot)
    {
        if (blockingEquipmentSlot is null)
        {
            UpdateItemVisual(equipmentSlot.Item);
            Darken(false);
            return;
        }

        UpdateItemVisual(blockingEquipmentSlot.Item);
        Darken();
    }

    private void OnItemChanged(EquipmentSlot equipmentSlot, EquipmentItem oldItem, EquipmentItem newItem)
    {
        if (equipmentSlot.BlockedBy is not null)
        {
            UpdateItemVisual(equipmentSlot.BlockedBy.Item);
            Darken();
            return;
        }

        UpdateItemVisual(newItem);
        Darken(false);
    }

    private void UpdateEquipmentSlotVisual(EquipmentSlot equipmentSlot)
    {
        if (equipmentSlot.BlockedBy is not null)
        {
            UpdateItemVisual(equipmentSlot.BlockedBy.Item);
            Darken();
            return;
        }

        UpdateItemVisual(equipmentSlot.Item);
        Darken(false);
    }

    private void UpdateItemVisual(EquipmentItem item)
    {
        if (item is null)
        {
            _itemImage.enabled = false;
            _icon.enabled = true;
            _gridCell.color = DataHolder.Instance.GetGridColor(GridCellState.Free);
        }
        else
        {
            _itemImage.enabled = true;
            _icon.enabled = false;
            _itemImage.sprite = item.BaseItem.ItemData.Image;
            _gridCell.color = DataHolder.Instance.GetGridItemColor(item.Level);
        }
    }

    private void Highlight(HighlightType type)
    {
        _highlighting.color = GetColor(type);
        _highlighting.enabled = type is not HighlightType.Neutral;
    }

    private void Darken(bool value = true)
    {
        _darkening.enabled = value;
    }

    public enum HighlightType
    {
        CanBeEquipped,
        Blocking,
        Blocked,
        Neutral
    }

    public Color GetColor(HighlightType highlightType)
    {
        return highlightType switch
        {
            HighlightType.CanBeEquipped => Color.green,
            HighlightType.Blocking => Color.yellow,
            HighlightType.Blocked => Color.red,
            HighlightType.Neutral => Color.white,
            _ => throw new ArgumentOutOfRangeException(nameof(highlightType), highlightType, null)
        };
    }

    private EquipmentSlot GetEquipmentSlot() =>
        PlayerUnitsController.Instance.CurrentUnit.Equipment.GetEquipmentSlot(_equipmentSlotType);
}