using System;
using System.Collections.Generic;

namespace DefaultNamespace.Battle
{
    public class Equipment
    {
        private EquipmentSlot _helmet;
        private EquipmentSlot _armor;
        private EquipmentSlot _boots;
        private EquipmentSlot _mainWeapon;
        private EquipmentSlot _secondaryWeapon;
        private EquipmentSlot _acessory1;
        private EquipmentSlot _acessory2;
        public EquipmentSlot Helmet => _helmet;
        public EquipmentSlot Armor => _armor;
        public EquipmentSlot Boots => _boots;
        public EquipmentSlot MainWeapon => _mainWeapon;
        public EquipmentSlot SecondaryWeapon => _secondaryWeapon;
        public EquipmentSlot Acessory1 => _acessory1;
        public EquipmentSlot Acessory2 => _acessory2;
        public List<EquipmentSlot> EquipmentSlots { get; private set; }

        public Equipment()
        {
            _helmet = new EquipmentSlot(this, EquipmentSlotType.Helmet);
            _armor = new EquipmentSlot(this, EquipmentSlotType.Armor);
            _boots = new EquipmentSlot(this, EquipmentSlotType.Boots);
            _mainWeapon = new EquipmentSlot(this, EquipmentSlotType.MainWeapon);
            _secondaryWeapon = new EquipmentSlot(this, EquipmentSlotType.SecondaryWeapon);
            _acessory1 = new EquipmentSlot(this, EquipmentSlotType.Accessory1);
            _acessory2 = new EquipmentSlot(this, EquipmentSlotType.Accessory2);
            EquipmentSlots = new List<EquipmentSlot>();
            EquipmentSlots.Add(_helmet);
            EquipmentSlots.Add(_armor);
            EquipmentSlots.Add(_boots);
            EquipmentSlots.Add(_mainWeapon);
            EquipmentSlots.Add(_secondaryWeapon);
            EquipmentSlots.Add(_acessory1);
            EquipmentSlots.Add(_acessory2);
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
                EquipmentSlotType.Accessory1 => _acessory1,
                EquipmentSlotType.Accessory2 => _acessory2,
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
    }
}