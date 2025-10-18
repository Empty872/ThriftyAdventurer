using System;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class EquipmentSlot
    {
        private Equipment _equipment;
        private Item _item;
        private EquipmentSlot _blockedBy;
        public Item Item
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
        public event Action<EquipmentSlot, Item, Item> OnItemChanged;
        public event Action<EquipmentSlot, EquipmentSlot> OnBlocked;

        public EquipmentSlot(Equipment equipment, EquipmentSlotType equipmentSlotType)
        {
            _equipment = equipment;
            EquipmentSlotType = equipmentSlotType;
            EquipmentType = Equipment.GetEquipmentType(equipmentSlotType);
        }


        public Item TryInteract(Item item)
        {
            if (item is null)
            {
                return TryTakeGridItem();
            }

            return TryUseItem(item);
        }

        private Item TryTakeGridItem()
        {
            if (Item is null)
            {
                return null;
            }

            var gridItem = Item;
            Item = null;
            gridItem.gameObject.SetActive(true);
            return gridItem;
        }

        private Item TryUseItem(Item item)
        {
            if (item.ItemData.EquipmentType != EquipmentType)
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

        private Item TryPlaceGridItem(Item item)
        {
            Debug.Log($"{item.ItemData.EquipmentType}, {EquipmentType}");
            if (BlockedBy is not null || item.ItemData.EquipmentType != EquipmentType)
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

            foreach (var slotType in item.ItemData.ExtraSlots)
            {
                _equipment.GetEquipmentSlot(slotType).Block(this);
            }

            return oldItem;
        }

        private bool TryMergeGridItem(Item item) => Item.TryMerge(item);

        public void RemoveItemToInventory()
        {
            var item = TryTakeGridItem();
            Debug.Log($"{item} must be removed");
            if (item is not null)
            {
                LevelGrid.Instance.InventoryGridSystem.SpawnGridItem(item);
            }
        }

        public void Block(EquipmentSlot slot)
        {
            BlockedBy = slot;
            slot.OnItemChanged += OtherSlot_OnItemChanged;
            RemoveItemToInventory();
        }

        private void OtherSlot_OnItemChanged(EquipmentSlot slot, Item oldItem, Item newItem)
        {
            if (newItem is null || !newItem.ItemData.ExtraSlots.Contains(EquipmentSlotType))
            {
                BlockedBy = null;
            }

            slot.OnItemChanged -= OtherSlot_OnItemChanged;
        }
    }
}