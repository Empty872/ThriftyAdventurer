using System;
using UnityEngine;

namespace DefaultNamespace.DataContainers
{
    [Serializable]
    public class UniversalItem
    {
        [SerializeField] private BaseItem _itemPrefab;
        [SerializeField] private int _level;
        public BaseItem ItemPrefab => _itemPrefab;
        public int Level => _level;
    }
}