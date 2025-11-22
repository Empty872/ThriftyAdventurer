using DefaultNamespace.Battle;
using UnityEngine.Serialization;

namespace Saves
{
    [System.Serializable]
    public class StagesProgressSave : ISaveable
    {
        public int currentStageIndex;
        public int currentStagesSetIndex;
        // public StageType CurrentStageType;
        public StagesSet currentStagesSet;

        public static StagesProgressSave Create(GameController gameController)
        {
            return new StagesProgressSave()
            {
                currentStageIndex = gameController.CurrentStageIndex,
                currentStagesSetIndex = gameController.CurrentStagesSetIndex,
                // CurrentStageType = gameController.CurrentStage.GetStageType(),
                currentStagesSet = gameController.CurrentStagesSet
            };
        }

        public bool IsNull() => currentStageIndex <= 1;
    }
}