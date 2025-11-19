using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle;
using UnityEngine;

public class StageFactory : MonoSingleton<StageFactory>
{
    [SerializeField] private SerializedDictionary<StageType, Stage> _stagePrefabs = new();
    private Dictionary<StageType, int> _stageChances = new();
    public Dictionary<StageType, int> StageChances => _stageChances;

    protected override void Awake()
    {
        base.Awake();
        foreach (var stageChance in DataHolder.Instance.BaseStageChances)
        {
            _stageChances.Add(stageChance.Key, stageChance.Value);
        }
    }

    public Stage Create(StageType stageType, Vector3 stagePosition, BiomeType biomeType)
    {
        var stagePrefab = _stagePrefabs[stageType];
        var stage = Instantiate(stagePrefab, stagePosition, Quaternion.identity);
        stage.Initialize(biomeType);
        return stage;
    }

    public Stage CreateRandomStage(Vector3 stagePosition, BiomeType biomeType)
    {
        var stage = _stageChances.GetRandomElement();
        foreach (var stageChanceKey in _stageChances.Keys.ToList())
        {
            _stageChances[stageChanceKey] += 1;
        }

        _stageChances[stage] = DataHolder.Instance.BaseStageChances[stage];
        return Create(stage, stagePosition, biomeType);
    }
}