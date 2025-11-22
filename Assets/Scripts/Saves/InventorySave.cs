using System.Collections.Generic;
using DefaultNamespace;
using Unity.VisualScripting;

namespace Saves
{
    [System.Serializable]
    public class InventorySave : ISaveable
    {
        public List<InventoryItemSave> inventoryItems;

        public static InventorySave Create(GridSystem gridSystem)
        {
            var allItems = new List<BaseItem>();
            var allItemSaves = new List<InventoryItemSave>();
            for (int y = 0; y < gridSystem.Height; y++)
            {
                for (int x = 0; x < gridSystem.Width; x++)
                {
                    var gridPosition = new GridPosition(x, y);
                    var item = gridSystem.GetGridCell(gridPosition).Item;
                    if (item is not null && !allItems.Contains(item))
                    {
                        allItems.Add(item);
                        allItemSaves.Add(InventoryItemSave.Create(item, gridPosition));
                    }
                }
            }

            return new InventorySave()
            {
                inventoryItems = allItemSaves
            };
        }
                public bool IsNull() => false;

    }
    [System.Serializable]

    public class InventoryItemSave
    {
        public UniversalItemSave universalItemSave;
        public GridPosition gridPosition;

        public static InventoryItemSave Create(BaseItem baseItem, GridPosition gridPosition)
        {
            var itemLevel = 0;
            if (baseItem.TryGetComponent(out EquipmentItem equipmentItem))
            {
                itemLevel = equipmentItem.Level;
            }

            return new InventoryItemSave()
            {
                universalItemSave = UniversalItemSave.Create(baseItem, itemLevel),
                gridPosition = gridPosition
            };
        }
        public bool IsNull() => universalItemSave.IsNull();

    }
}