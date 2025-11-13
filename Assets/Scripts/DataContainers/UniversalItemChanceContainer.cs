using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "UniversalItemChanceContainer",
    menuName = "ScriptableObjects/UniversalItemChanceContainer")]
public class UniversalItemChanceContainer : ScriptableObject
{
    [SerializeField] private bool _useOneLevel = true;
    [SerializeField] private int _level;
    [SerializeField] private SerializedDictionary<UniversalItemChance, int> _itemChances;
    public int Count => _itemChances.Count;
    public bool ContainsKey(UniversalItemChance key) => _itemChances.ContainsKey(key);

    public bool TryGetValue(UniversalItemChance key, out int value) => _itemChances.TryGetValue(key, out value);

    public int this[UniversalItemChance key] => _itemChances[key];

    public IEnumerable<UniversalItemChance> Keys => _itemChances.Keys;
    public IEnumerable<int> Values => _itemChances.Values;

    // public SerializedDictionary<T, A> Dictionary => _dictionary;
    public UniversalItem GetRandomUniversalItem()
    {
        return GetUniversalItem(_itemChances.GetRandomElement());
    }

    public UniversalItem GetUniversalItem(UniversalItemChance universalItemChance)
    {
        if (_useOneLevel)
        {
            return universalItemChance.UniversalItemDataContainer.GetUniversalItem(_level);
        }

        return universalItemChance.UniversalItemDataContainer.GetUniversalItem(universalItemChance.Level);
    }
}

[Serializable]
public class UniversalItemChance
{
    [SerializeField] private UniversalItemDataContainer _universalItemDataContainer;
    [SerializeField] private int _level;
    public UniversalItemDataContainer UniversalItemDataContainer => _universalItemDataContainer;
    public int Level => _level;
    public UniversalItem GetUniversalItem() => _universalItemDataContainer.GetUniversalItem(Level);
}