using System;
using AYellowpaper.SerializedCollections;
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

    public class UniversalItem
    {
        public BaseItem BaseItem { get; private set; }
        public int Level { get; private set; }
        public int Cost { get; private set; }

        public static UniversalItem Create(BaseItem baseItem, int level, int cost)
        {
            return new UniversalItem
            {
                BaseItem = baseItem,
                Level = level,
                Cost = cost,
            };
        }
    }
}