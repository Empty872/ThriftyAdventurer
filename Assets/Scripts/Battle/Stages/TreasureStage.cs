using System;
using System.Collections.Generic;
using UnityEngine;

public class TreasureStage : Stage
{
    [SerializeField] private Chest _chest;
    [SerializeField] private ChestVisual _chestVisual;
    public Chest Chest => _chest;

    public void Start()
    {
        _chest.OnItemsGotten += ChestOnItemsGotten;
    }

    private void ChestOnItemsGotten()
    {
        CompleteStage();
    }

    public override void StartStage()
    {
    }

    // public void Initialize()
    // {
    //     var chestData = DataHolder.Instance.GetRandomChest();
    //     _chest.Initialize(chestData);
    //     _chestVisual.Change(chestData.ChestType);
    // }

    public void InitializeRandom()
    {
        var chestData = DataHolder.Instance.GetRandomChest();
        _chest.Initialize(chestData);
        _chestVisual.Change(chestData.ChestType);
    }
}