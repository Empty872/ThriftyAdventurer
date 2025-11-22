using System;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class EquipmentSlot
    {
        private Equipment _equipment;
        private EquipmentItem _item;
        private EquipmentSlot _blockedBy;
        public EquipmentItem Item
        {
            get => _item;
            private set
            {
                var oldItem = _item;
                _item = value;
                OnItemChanged?.Invoke(this, oldItem, _item);
            }
        }
        public EquipmentSlot BlockedBy
        {
            get => _blockedBy;
            private set
            {
                _blockedBy = value;
                OnBlocked?.Invoke(this, _blockedBy);
            }
        }

        public EquipmentType EquipmentType { get; private set; }
        public EquipmentSlotType EquipmentSlotType { get; private set; }
        public event Action<EquipmentSlot, EquipmentItem, EquipmentItem> OnItemChanged;
        public event Action<EquipmentSlot, EquipmentSlot> OnBlocked;

        public EquipmentSlot(Equipment equipment, EquipmentSlotType equipmentSlotType)
        {
            _equipment = equipment;
            EquipmentSlotType = equipmentSlotType;
            EquipmentType = Equipment.GetEquipmentType(equipmentSlotType);
        }


        public EquipmentItem TryInteract(EquipmentItem item)
        {
            if (item is null)
            {
                return TryTakeGridItem();
            }

            return TryUseItem(item);
        }

        public EquipmentItem TryTakeGridItem()
        {
            if (Item is null)
            {
                return null;
            }

            var gridItem = Item;
            Item = null;
            gridItem.gameObject.SetActive(true);
            // gridItem.transform.SetParent(LevelGrid.Instance.LocationInventoryHideable.transform.root);
            return gridItem;
        }

        public EquipmentItem TryUseItem(EquipmentItem item)
        {
            if (item.EquipmentItemData.EquipmentType != EquipmentType)
            {
                return item;
            }

            if (Item is null)
            {
                return TryPlaceGridItem(item);
            }

            if (!TryMergeGridItem(item))
            {
                return TryPlaceGridItem(item);
            }

            return null;
        }

        private EquipmentItem TryPlaceGridItem(EquipmentItem item)
        {
            if (BlockedBy is not null || item.EquipmentItemData.EquipmentType != EquipmentType)
            {
                return item;
            }

            var oldItem = Item;
            Item = item;
            Item.gameObject.SetActive(false);
            if (oldItem is not null)
            {
                oldItem.gameObject.SetActive(true);
            }

            foreach (var slotType in item.EquipmentItemData.ExtraSlots)
            {
                _equipment.GetEquipmentSlot(slotType).Block(this);
            }

            return oldItem;
        }

        private bool TryMergeGridItem(EquipmentItem item)
        {
            if (!Item.CanMerge(item))
            {
                return false;
            }

            var equippedItem = TryTakeGridItem();
            equippedItem.Merge(item);
            TryPlaceGridItem(equippedItem);
            return true;
        }

        public void RemoveItemToInventory()
        {
            var item = TryTakeGridItem();
            if (item is not null)
            {
                LevelGrid.Instance.TryPlaceItemInPlayerInventory(item.BaseItem);
            }
        }

        public void Block(EquipmentSlot slot)
        {
            BlockedBy = slot;
            slot.OnItemChanged += OtherSlot_OnItemChanged;
            RemoveItemToInventory();
        }

        private void OtherSlot_OnItemChanged(EquipmentSlot slot, EquipmentItem oldItem, EquipmentItem newItem)
        {
            if (newItem is null || !newItem.EquipmentItemData.ExtraSlots.Contains(EquipmentSlotType))
            {
                BlockedBy = null;
            }

            slot.OnItemChanged -= OtherSlot_OnItemChanged;
        }
    }
}