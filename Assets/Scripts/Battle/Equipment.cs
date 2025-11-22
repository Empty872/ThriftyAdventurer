using System;
using System.Collections.Generic;
using Saves;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class Equipment
    {
        private EquipmentSlot _helmet;
        private EquipmentSlot _armor;
        private EquipmentSlot _boots;
        private EquipmentSlot _mainWeapon;
        private EquipmentSlot _secondaryWeapon;
        private EquipmentSlot _accessory1;
        private EquipmentSlot _accessory2;
        public EquipmentSlot Helmet => _helmet;
        public EquipmentSlot Armor => _armor;
        public EquipmentSlot Boots => _boots;
        public EquipmentSlot MainWeapon => _mainWeapon;
        public EquipmentSlot SecondaryWeapon => _secondaryWeapon;
        public EquipmentSlot Accessory1 => _accessory1;
        public EquipmentSlot Accessory2 => _accessory2;
        public List<EquipmentSlot> EquipmentSlots { get; private set; }

        public Equipment()
        {
            _helmet = new EquipmentSlot(this, EquipmentSlotType.Helmet);
            _armor = new EquipmentSlot(this, EquipmentSlotType.Armor);
            _boots = new EquipmentSlot(this, EquipmentSlotType.Boots);
            _mainWeapon = new EquipmentSlot(this, EquipmentSlotType.MainWeapon);
            _secondaryWeapon = new EquipmentSlot(this, EquipmentSlotType.SecondaryWeapon);
            _accessory1 = new EquipmentSlot(this, EquipmentSlotType.Accessory1);
            _accessory2 = new EquipmentSlot(this, EquipmentSlotType.Accessory2);
            EquipmentSlots = new List<EquipmentSlot>();
            EquipmentSlots.Add(_helmet);
            EquipmentSlots.Add(_armor);
            EquipmentSlots.Add(_boots);
            EquipmentSlots.Add(_mainWeapon);
            EquipmentSlots.Add(_secondaryWeapon);
            EquipmentSlots.Add(_accessory1);
            EquipmentSlots.Add(_accessory2);
        }

        public EquipmentSlot GetEquipmentSlot(EquipmentSlotType equipmentSlotType)
        {
            return equipmentSlotType switch
            {
                EquipmentSlotType.Helmet => _helmet,
                EquipmentSlotType.Armor => _armor,
                EquipmentSlotType.Boots => _boots,
                EquipmentSlotType.MainWeapon => _mainWeapon,
                EquipmentSlotType.SecondaryWeapon => _secondaryWeapon,
                EquipmentSlotType.Accessory1 => _accessory1,
                EquipmentSlotType.Accessory2 => _accessory2,
                _ => throw new ArgumentOutOfRangeException(nameof(equipmentSlotType), equipmentSlotType, null)
            };
        }

        public static EquipmentType GetEquipmentType(EquipmentSlotType slotType)
        {
            return slotType switch
            {
                EquipmentSlotType.Helmet => EquipmentType.Helmet,
                EquipmentSlotType.Armor => EquipmentType.Armor,
                EquipmentSlotType.Boots => EquipmentType.Boots,
                EquipmentSlotType.MainWeapon => EquipmentType.MainWeapon,
                EquipmentSlotType.SecondaryWeapon => EquipmentType.SecondaryWeapon,
                EquipmentSlotType.Accessory1 => EquipmentType.Accessory,
                EquipmentSlotType.Accessory2 => EquipmentType.Accessory,
                _ => throw new ArgumentOutOfRangeException(nameof(slotType), slotType, null)
            };
        }

        public static List<EquipmentSlotType> GetEquipmentSlotTypes(EquipmentType equipmentType)
        {
            return equipmentType switch
            {
                EquipmentType.Helmet => new List<EquipmentSlotType> { EquipmentSlotType.Helmet },
                EquipmentType.Armor => new List<EquipmentSlotType> { EquipmentSlotType.Armor },
                EquipmentType.Boots => new List<EquipmentSlotType> { EquipmentSlotType.Boots },
                EquipmentType.MainWeapon => new List<EquipmentSlotType> { EquipmentSlotType.MainWeapon },
                EquipmentType.SecondaryWeapon => new List<EquipmentSlotType> { EquipmentSlotType.SecondaryWeapon },
                EquipmentType.Accessory => new List<EquipmentSlotType>
                    { EquipmentSlotType.Accessory1, EquipmentSlotType.Accessory2 },
                _ => throw new ArgumentOutOfRangeException(nameof(equipmentType), equipmentType, null)
            };
        }

        public void RestoreSave(EquipmentSave equipmentSave)
        {
            // Debug.Log(equipmentSave.HelmetItem);
            // Debug.Log(equipmentSave.HelmetItem.);
            if (!equipmentSave.helmetItem.IsNull())
            {
                _helmet.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.helmetItem.baseItemName).GetComponent<EquipmentItem>(), equipmentSave.helmetItem.level));
            }

            if (!equipmentSave.armorItem.IsNull())
            {
                _armor.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.armorItem.baseItemName).GetComponent<EquipmentItem>(), equipmentSave.armorItem.level));
            }

            if (!equipmentSave.bootsItem.IsNull())
            {
                _boots.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.bootsItem.baseItemName).GetComponent<EquipmentItem>(), equipmentSave.bootsItem.level));
            }

            if (!equipmentSave.mainWeaponItem.IsNull())
            {
                MainWeapon.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.mainWeaponItem.baseItemName).GetComponent<EquipmentItem>(),
                    equipmentSave.mainWeaponItem.level));
            }

            if (!equipmentSave.secondaryWeaponItem.IsNull())
            {
                SecondaryWeapon.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.secondaryWeaponItem.baseItemName).GetComponent<EquipmentItem>(),
                    equipmentSave.secondaryWeaponItem.level));
            }

            if (!equipmentSave.accessoryItem1.IsNull())
            {
                _accessory1.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.accessoryItem1.baseItemName).GetComponent<EquipmentItem>(),
                    equipmentSave.accessoryItem1.level));
            }

            if (!equipmentSave.accessoryItem2.IsNull())
            {
                _accessory2.TryUseItem(ItemFactory.Instance.Create(ItemManager.Instance.GetBaseItem(
                    equipmentSave.accessoryItem2.baseItemName).GetComponent<EquipmentItem>(),
                    equipmentSave.accessoryItem2.level));
            }
        }
    }
}