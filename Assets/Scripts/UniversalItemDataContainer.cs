using System;
using AYellowpaper.SerializedCollections;
using Saves;
using UnityEngine;

namespace DefaultNamespace
{
    [CreateAssetMenu(fileName = "UniversalItemDataContainer",
        menuName = "ScriptableObjects/UniversalItemDataContainer")]
    public class UniversalItemDataContainer : ScriptableObject
    {
        [SerializeField] private UniversalItemData _universalItemData;
        public UniversalItem GetUniversalItem(int level) => _universalItemData.GetUniversalItem(level);
    }

    [Serializable]
    public class UniversalItemData
    {
        [SerializeField] private BaseItem _baseItem;
        [SerializeField] private SerializedDictionary<int, int> _levelToCost;

        public UniversalItem GetUniversalItem(int level)
        {
            return UniversalItem.Create(_baseItem, level, _levelToCost[level]);
        }
        // [SerializeField] private int _level;
        // [SerializeField] private int _shopCost;
    }

    [Serializable]
    public class UniversalItem
    {
        [SerializeField] private BaseItem _baseItem;
        [SerializeField] private int _level;
        [SerializeField] private int _cost;
        public BaseItem BaseItem => _baseItem;
        public int Level => _level;
        public int Cost => _cost;

        public static UniversalItem Create(BaseItem baseItem, int level, int cost)
        {
            return new UniversalItem
            {
                _baseItem = baseItem,
                _level = level,
                _cost = cost,
            };
        }

        public static UniversalItem Create(BaseItem baseItem, int level)
        {
            return new UniversalItem
            {
                _baseItem = baseItem,
                _level = level,
            };
        }

        public static UniversalItem Create(UniversalItemSave universalItemSave)
        {
            return new UniversalItem
            {
                _baseItem = ItemManager.Instance.GetBaseItem(universalItemSave.baseItemName),
                _level = universalItemSave.level,
                _cost = 0
            };
        }
    }
}