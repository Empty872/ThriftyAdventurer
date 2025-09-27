using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class StageFactory : MonoSingleton<StageFactory>
{
    [SerializeField] private SerializedDictionary<StageType, Stage> _stagePrefabs = new();
    private Dictionary<StageType, int> _stageChances = new();

    private void Awake()
    {
        foreach (var stageChance in DataHolder.Instance.BaseStageChances)
        {
            _stageChances.Add(stageChance.Key, stageChance.Value);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    public Stage Create(StageType stageType, Vector3 stagePosition)
    {
        var stagePrefab = _stagePrefabs[stageType];
        var stage = Instantiate(stagePrefab, stagePosition, Quaternion.identity);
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
        var stage = _stageChances.GetRandomElement();
        foreach (var stageChanceKey in _stageChances.Keys.ToList())
        {
            _stageChances[stageChanceKey] += 1;
        }
        _stageChances[stage] = DataHolder.Instance.BaseStageChances[stage];
        return Create(stage, stagePosition);
    }
}