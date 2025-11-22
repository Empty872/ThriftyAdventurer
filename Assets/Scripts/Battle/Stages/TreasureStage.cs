using DefaultNamespace.Battle;
using UnityEngine;

public class TreasureStage : Stage
{
    [SerializeField] private Transform _unitLootPoint;
    [SerializeField] private Chest _chest;
    [SerializeField] private ChestVisual _chestVisual;
    public Transform UnitLootPoint => _unitLootPoint;
    public Chest Chest => _chest;

    public override void StartStage()
    {
    }

    public override StageType GetStageType() => StageType.Treasure;

    public override void Initialize(BiomeType biomeType)
    {
        base.Initialize(biomeType);
        InitializeRandom();
    }

    public void InitializeRandom()
    {
        var chestData = DataHolder.Instance.GetRandomChest();
        _chest.Initialize(chestData);
        _chestVisual.Change(chestData.ChestType);
    }

    public void Loot()
    {
        var items = _chest.GetItems();
        LevelGrid.Instance.LocationInventoryGridSystem.TryPlaceItems(items);
        CompleteStage();
    }
}