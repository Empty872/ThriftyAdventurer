using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using DefaultNamespace.Battle;
using DefaultNamespace.UI;
using UnityEngine;

public class DataHolder : MonoSingleton<DataHolder>
{
    [SerializeField] private GridColorDataContainer _gridColorDataContainer;
    [SerializeField] private ItemColorDataContainer _itemColorDataContainer;
    [SerializeField] private LevelItemContainer _levelItemContainer;
    [SerializeField] private CostEnemyContainer _costEnemyContainer;
    [SerializeField] private CostEnemyContainer _costBossContainer;
    [SerializeField] private ChestChanceContainer _chestChanceContainer;
    [SerializeField] private StageChanceContainer _stageChanceContainer;
    [SerializeField] private CharacteristicColorContainer _characteristicColorContainer;
    public CostEnemyContainer CostEnemyContainer => _costEnemyContainer;
    public CostEnemyContainer CostBossContainer => _costBossContainer;


    public List<int> GetEnemiesCosts(BiomeType biomeType)
    {
        return UniversalGet(_costEnemyContainer, biomeType).Keys.ToList();
    }

    public List<int> GetBossesCosts(BiomeType biomeType)
    {
        return UniversalGet(_costBossContainer, biomeType).Keys.ToList();
    }

    public Dictionary<StageType, int> BaseStageChances => _stageChanceContainer.Dictionary;

    public Color GetGridColor(GridCellState gridCellState) => UniversalGet(_gridColorDataContainer, gridCellState);
    public Color GetGridItemColor(int level) => UniversalGet(_itemColorDataContainer, level);
    public List<EquipmentItem> GetEquipmentItems(int level) => UniversalGet(_levelItemContainer, level);

    public List<Enemy> GetEnemies(BiomeType biomeType, int cost)
    {
        var dictionary = UniversalGet(_costEnemyContainer, biomeType);
        return UniversalGet(dictionary, cost);
    }

    public List<Enemy> GetBosses(BiomeType biomeType, int cost)
    {
        var dictionary = UniversalGet(_costBossContainer, biomeType);
        return UniversalGet(dictionary, cost);
    }

    public ChestData GetRandomChest() => _chestChanceContainer.GetRandomChest();

    private T UniversalGet<T, F>(IReadOnlyDictionary<F, T> dictionary, F key)
    {
        if (!dictionary.ContainsKey(key))
        {
            throw new ArgumentException($"No type {key} in dictionary {dictionary}");
        }

        var element = dictionary[key];
        if (element is not null)
        {
            return element;
        }

        throw new ArgumentException("No element");
    }

    public EquipmentItem GetRandomEquipmentItem(int level = 1)
    {
        return GetEquipmentItems(level).GetRandomElement();
    }

    public Color GetColor(CharacteristicColor characteristicColor)
    {
        return UniversalGet(_characteristicColorContainer.Dictionary, characteristicColor);
    }
}