using System;
using System.Collections.Generic;
using System.Linq;

namespace DefaultNamespace.Battle
{
    public class StagesSet
    {
        private int _stagesCount;
        private int _currentIndex;
        private BiomeType _biomeType;
        private List<StageType> _stageTypes;
        public BiomeType BiomeType => _biomeType;

        public StageType GetStageType()
        {
            if (IsStageSetEnded())
            {
                throw new Exception("StageSet was completed");
            }

            _currentIndex++;
            return _stageTypes[_currentIndex - 1];
        }

        public bool IsStageSetEnded() => _currentIndex >= _stagesCount;

        public static StagesSet Create()
        {
            var stagesCount = 10;
            var currentIndex = 0;
            // var minTreasureStages = 1;
            // var minShopStages = 1;
            // var minMercenaryStages = 1;
            var stageTypes = new List<StageType>();
            var biomeType = DataHolder.Instance.CostEnemyContainer.Keys.ToList().GetRandomElement();
            var battleStageIndexes = new List<int>();
            for (int i = 0; i < stagesCount - 1; i++)
            {
                var stage = StageFactory.Instance.StageChances.GetRandomElement();
                if (stage == StageType.Battle)
                {
                    battleStageIndexes.Add(i);
                }

                stageTypes.Add(stage);
            }


            if (!stageTypes.Contains(StageType.Treasure))
            {
                if (battleStageIndexes.Count > 0)
                {
                    stageTypes[battleStageIndexes.GetRandomElement()] = StageType.Treasure;
                }
                else
                {
                    stageTypes[UnityEngine.Random.Range(0, stageTypes.Count)] = StageType.Treasure;
                }
            }

            if (!stageTypes.Contains(StageType.Shop))
            {
                if (battleStageIndexes.Count > 0)
                {
                    stageTypes[battleStageIndexes.GetRandomElement()] = StageType.Shop;
                }
                else
                {
                    stageTypes[UnityEngine.Random.Range(0, stageTypes.Count)] = StageType.Shop;
                }
            }

            if (!stageTypes.Contains(StageType.Mercenary))
            {
                if (battleStageIndexes.Count > 0)
                {
                    stageTypes[battleStageIndexes.GetRandomElement()] = StageType.Mercenary;
                }
                else
                {
                    stageTypes[UnityEngine.Random.Range(0, stageTypes.Count)] = StageType.Mercenary;
                }
            }

            stageTypes.Add(StageType.Boss);

            return new StagesSet
            {
                _stagesCount = stagesCount,
                _currentIndex = currentIndex,
                _biomeType = biomeType,
                _stageTypes = stageTypes
            };
        }

        public static StagesSet CreateFirst()
        {
            var stagesCount = 10;
            var currentIndex = 0;
            // var minTreasureStages = 1;
            // var minShopStages = 1;
            // var minMercenaryStages = 1;
            var stageTypes = new List<StageType>();
            var biomeType = DataHolder.Instance.CostEnemyContainer.Keys.ToList().GetRandomElement();
            var battleStageIndexes = new List<int>();
            stageTypes.Add(StageType.Treasure);
            // stageTypes.Add(StageType.Mercenary);
            // stageTypes.Add(StageType.Mercenary);
            // stageTypes.Add(StageType.Mercenary);
            // stageTypes.Add(StageType.Battle);
            // stageTypes.Add(StageType.Shop);

            // stageTypes.Add(StageType.Battle);
            for (int i = 1; i < 3; i++)
            {
                // stageTypes.Add(StageType.Shop);
                stageTypes.Add(StageType.Battle);
            }

            for (int i = 3; i < stagesCount; i++)
            {
                var stage = StageFactory.Instance.StageChances.GetRandomElement();
                if (stage == StageType.Battle)
                {
                    battleStageIndexes.Add(i);
                }

                stageTypes.Add(stage);
            }

            if (!stageTypes.Contains(StageType.Shop))
            {
                if (battleStageIndexes.Count > 0)
                {
                    stageTypes[battleStageIndexes.GetRandomElement()] = StageType.Shop;
                }
                else
                {
                    stageTypes[UnityEngine.Random.Range(0, stageTypes.Count)] = StageType.Shop;
                }
            }

            if (!stageTypes.Contains(StageType.Mercenary))
            {
                if (battleStageIndexes.Count > 0)
                {
                    stageTypes[battleStageIndexes.GetRandomElement()] = StageType.Mercenary;
                }
                else
                {
                    stageTypes[UnityEngine.Random.Range(0, stageTypes.Count)] = StageType.Mercenary;
                }
            }

            return new StagesSet
            {
                _stagesCount = stagesCount,
                _currentIndex = currentIndex,
                _biomeType = biomeType,
                _stageTypes = stageTypes
            };
        }
    }
}