using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;

public class DataHolder : MonoSingleton<DataHolder>
{
    [SerializeField] private GridColorDataContainer _gridColorDataContainer;
    [FormerlySerializedAs("_gridItemColorDataContainer")] [SerializeField] private ItemColorDataContainer itemColorDataContainer;
    [SerializeField] private LevelItemContainer _levelItemContainer;
    [SerializeField] private CostEnemyContainer _costEnemyContainer;
    public List<int> EnemiesCosts => _costEnemyContainer.Keys.ToList();

    public Color GetGridColor(GridCellState gridCellState) => UniversalGet(_gridColorDataContainer, gridCellState);
    public Color GetGridItemColor(int level) => UniversalGet(itemColorDataContainer, level);
    public List<ItemData> GetItems(int level) => UniversalGet(_levelItemContainer, level);
    public List<Enemy> GetEnemies(int cost) => UniversalGet(_costEnemyContainer, cost);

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

    public ItemData GetRandomItem(int level = 1)
    {
        return GetItems(level).GetRandomItem();
    }
}