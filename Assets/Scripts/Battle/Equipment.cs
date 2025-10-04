using System;
using System.Collections.Generic;

namespace DefaultNamespace.Battle
{
    public class Equipment
    {
        private EquipmentSlot _helmet;
        private EquipmentSlot _armor;
        private EquipmentSlot _boots;
        private EquipmentSlot _weapon;
        private EquipmentSlot _acessory1;
        private EquipmentSlot _acessory2;
        public EquipmentSlot Helmet => _helmet;
        public EquipmentSlot Armor => _armor;
        public EquipmentSlot Boots => _boots;
        public EquipmentSlot Weapon => _weapon;
        public EquipmentSlot Acessory1 => _acessory1;
        public EquipmentSlot Acessory2 => _acessory2;
        public List<EquipmentSlot> EquipmentSlots { get; private set; }

        public Equipment()
        {
            _helmet = new EquipmentSlot(EquipmentSlotType.Helmet);
            _armor = new EquipmentSlot(EquipmentSlotType.Armor);
            _boots = new EquipmentSlot(EquipmentSlotType.Boots);
            _weapon = new EquipmentSlot(EquipmentSlotType.MainWeapon);
            _acessory1 = new EquipmentSlot(EquipmentSlotType.Accessory1);
            _acessory2 = new EquipmentSlot(EquipmentSlotType.Accessory2);
            EquipmentSlots = new List<EquipmentSlot>();
            EquipmentSlots.Add(_helmet);
            EquipmentSlots.Add(_armor);
            EquipmentSlots.Add(_boots);
            EquipmentSlots.Add(_weapon);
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
                EquipmentSlotType.MainWeapon => _weapon,
                EquipmentSlotType.Accessory1 => _acessory1,
                EquipmentSlotType.Accessory2 => _acessory2,
                _ => throw new ArgumentOutOfRangeException(nameof(equipmentSlotType), equipmentSlotType, null)
            };
        }
    }
}