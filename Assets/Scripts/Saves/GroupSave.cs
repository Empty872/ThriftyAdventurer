using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class GroupSave : ISaveable
    {
        public PlayerUnitSave playerUnitState1;
        public PlayerUnitSave playerUnitState2;
        public PlayerUnitSave playerUnitState3;
        public PlayerUnitSave playerUnitState4;
        public PlayerUnitSave playerUnitState5;
        public PlayerUnitSave playerUnitState6;

        public static GroupSave Create(Group group)
        {
            var units = new List<PlayerUnit>();
            foreach (var groupSlot in group.GroupSlots)
            {
                units.Add(groupSlot.PlayerUnit);
                // Debug.Log(groupSlot.PlayerUnit);
            }

            return new GroupSave
            {
                playerUnitState1 = units[0] != null ? PlayerUnitSave.Create(units[0]) : null,
                playerUnitState2 = units[1] != null ? PlayerUnitSave.Create(units[1]) : null,
                playerUnitState3 = units[2] != null ? PlayerUnitSave.Create(units[2]) : null,
                playerUnitState4 = units[3] != null ? PlayerUnitSave.Create(units[3]) : null,
                playerUnitState5 = units[4] != null ? PlayerUnitSave.Create(units[4]) : null,
                playerUnitState6 = units[5] != null ? PlayerUnitSave.Create(units[5]) : null,
            };
        }
        public bool IsNull() => false;
    }
}