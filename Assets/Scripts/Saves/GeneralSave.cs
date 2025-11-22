using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class GeneralSave : ISaveable
    {
        public GroupSave groupSave;
        public InventorySave inventorySave;
        public StagesProgressSave stagesProgressSave;
        public int moneyCount;

        public static GeneralSave Create(Group group, GridSystem gridSystem, GameController gameController,
            int moneyCount)
        {
            return new GeneralSave()
            {
                groupSave = GroupSave.Create(group),
                inventorySave = InventorySave.Create(gridSystem),
                stagesProgressSave = StagesProgressSave.Create(gameController),
                moneyCount = moneyCount,
            };
        }
        public bool IsNull() => stagesProgressSave.IsNull();

    }
}