using System;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;

public class DataHolder : MonoSingleton<DataHolder>
{
    [SerializeField] private GridColorDataContainer _gridColorDataContainer;
    [SerializeField] private GridItemColorDataContainer _gridItemColorDataContainer;
    public Color GetGridColor(GridCellState gridCellState) => UniversalGet(_gridColorDataContainer, gridCellState);
    public Color GetGridItemColor(int level) => UniversalGet(_gridItemColorDataContainer, level);
    [SerializeField] private List<GridItemData> _weapons;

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

    public GridItemData GetRandomWeapon() => _weapons.GetRandomItem();
}