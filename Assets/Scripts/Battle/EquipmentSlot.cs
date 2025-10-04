using System;

namespace DefaultNamespace.Battle
{
    public class EquipmentSlot
    {
        private Item _item;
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
        public EquipmentType EquipmentType { get; private set; }
        public EquipmentSlotType EquipmentSlotType { get; private set; }
        public event Action<EquipmentSlot, Item, Item> OnItemChanged;

        public EquipmentSlot(EquipmentSlotType equipmentSlotType)
        {
            EquipmentSlotType = equipmentSlotType;
            EquipmentType = equipmentSlotType switch
            {
                EquipmentSlotType.Helmet => EquipmentType.Helmet,
                EquipmentSlotType.Armor => EquipmentType.Armor,
                EquipmentSlotType.Boots => EquipmentType.Boots,
                EquipmentSlotType.MainWeapon => EquipmentType.MainWeapon,
                EquipmentSlotType.Accessory1 => EquipmentType.Accessory,
                EquipmentSlotType.Accessory2 => EquipmentType.Accessory,
                _ => throw new ArgumentOutOfRangeException(nameof(equipmentSlotType), equipmentSlotType, null)
            };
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
            if (Item is null)
            {
                if (!TryPlaceGridItem(item)) return item;
            }
            else
            {
                if (!TryMergeGridItem(item))
                {
                    return ChangeGridItem(item);
                }
            }

            return null;
        }

        private bool TryPlaceGridItem(Item item)
        {
            if (item.ItemData.EquipmentType != EquipmentType)
            {
                return false;
            }
            Item = item;
            item.gameObject.SetActive(false);
            return true;
        }

        private bool TryMergeGridItem(Item item) =>Item.TryMerge(item);

        private Item ChangeGridItem(Item item)
        {
            var placedGridItem = Item;
            Item = item;
            Item.gameObject.SetActive(false);
            placedGridItem.gameObject.SetActive(true);
            return placedGridItem;
        }
    }
}