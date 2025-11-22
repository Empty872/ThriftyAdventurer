using DefaultNamespace;
using JetBrains.Annotations;
using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class UniversalItemSave : ISaveable
    {
        public string baseItemName;
        public int level;


        public static UniversalItemSave Create(UniversalItem universalItem)
        {
            return new UniversalItemSave()
            {
                baseItemName = universalItem.BaseItem.ItemData.Name,
                level = universalItem.Level
            };
        }

        public static UniversalItemSave Create(BaseItem baseItem, int level)
        {
            return new UniversalItemSave()
            {
                baseItemName = baseItem.ItemData.Name,
                level = level
            };
        }

        public static UniversalItemSave Create(EquipmentItem equipmentItem)
        {
            return new UniversalItemSave()
            {
                baseItemName = equipmentItem.BaseItem.ItemData.Name,
                level = equipmentItem.Level
            };
        }

        public bool IsNull() => baseItemName == "";
    }
}