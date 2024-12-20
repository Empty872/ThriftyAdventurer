using System;
using System.Collections.Generic;
using UnityEngine;

public class TreasureStage : Stage
{
    [SerializeField] private Chest _chest;
    public Chest Chest => _chest;

    public void Start()
    {
        _chest.OnItemGotten += Chest_OnItemGotten;
    }

    private void Chest_OnItemGotten()
    {
        CompleteStage();
    }

    public override void StartStage()
    {
    }

    public void Initialize(ItemData itemData)
    {
        _chest.SetItem(itemData);
    }
}