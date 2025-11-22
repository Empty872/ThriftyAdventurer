using DefaultNamespace;
using DefaultNamespace.Battle;
using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class EquipmentSave : ISaveable
    {
        public UniversalItemSave helmetItem;
        public UniversalItemSave armorItem;
        public UniversalItemSave bootsItem;
        public UniversalItemSave mainWeaponItem;
        public UniversalItemSave secondaryWeaponItem;
        public UniversalItemSave accessoryItem1;
        public UniversalItemSave accessoryItem2;

        public static EquipmentSave Create(Equipment equipment)
        {
            var helmetEquipmentItem = equipment.Helmet.Item;
            var armorEquipmentItem = equipment.Armor.Item;
            var bootsEquipmentItem = equipment.Boots.Item;
            var mainWeaponEquipmentItem = equipment.MainWeapon.Item;
            var secondaryWeaponEquipmentItem = equipment.SecondaryWeapon.Item;
            var accessoryEquipmentItem1 = equipment.Accessory1.Item;
            var accessoryEquipmentItem2 = equipment.Accessory2.Item;
            return new EquipmentSave
            {
                helmetItem = helmetEquipmentItem == null
                    ? null
                    : UniversalItemSave.Create(helmetEquipmentItem),
                armorItem = armorEquipmentItem == null
                    ? null
                    : UniversalItemSave.Create(armorEquipmentItem),
                bootsItem = bootsEquipmentItem == null
                    ? null
                    : UniversalItemSave.Create(bootsEquipmentItem),
                mainWeaponItem = mainWeaponEquipmentItem == null
                    ? null
                    : UniversalItemSave.Create(mainWeaponEquipmentItem),
                secondaryWeaponItem = secondaryWeaponEquipmentItem == null
                    ? null
                    : UniversalItemSave.Create(secondaryWeaponEquipmentItem),
                accessoryItem1 = accessoryEquipmentItem1 == null
                    ? null
                    : UniversalItemSave.Create(accessoryEquipmentItem1),
                accessoryItem2 = accessoryEquipmentItem2 == null
                    ? null
                    : UniversalItemSave.Create(accessoryEquipmentItem2),
            };
        }

        public bool IsNull() => false;
    }
}