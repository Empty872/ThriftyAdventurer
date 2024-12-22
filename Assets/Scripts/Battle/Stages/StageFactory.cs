using System;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class StageFactory : MonoSingleton<StageFactory>
{
    [SerializeField] private SerializedDictionary<StageType, Stage> _stagePrefabs = new();

    // void Start()
    // {
    //     Create(StageType.Treasure);
    // }

    // Update is called once per frame
    void Update()
    {
    }

    public Stage Create(StageType stageType, Vector3 stagePosition)
    {
        var stage = Instantiate(_stagePrefabs[stageType], stagePosition, Quaternion.identity);
        switch (stage)
        {
            case BattleStage battleStage:
                battleStage.Initialize(GameManager.Instance.CurrentStageIndex);
                break;
            case TreasureStage treasureStage:
                treasureStage.InitializeRandom();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(stageType), stageType, null);
        }

        return stage;
    }

    public Stage CreateRandomStage(Vector3 stagePosition)
    {
        var stageType = Enum.GetValues(typeof(StageType)).GetRandomElement<StageType>();
        return Create(stageType, stagePosition);
    }
}