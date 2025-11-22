using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class PlayerUnitSave : ISaveable
    {
        public UniversalCharacteristicsStruct characteristics;
        public float health;
        public EquipmentSave equipmentSave;

        public static PlayerUnitSave Create(PlayerUnit playerUnit)
        {
            return new PlayerUnitSave
            {
                characteristics = playerUnit.Characteristics.UniversalCharacteristicsStruct,
                health = playerUnit.Characteristics.Health,
                equipmentSave = EquipmentSave.Create(playerUnit.Equipment)
            };
        }

        public bool IsNull() => health <= 0;
    }
}