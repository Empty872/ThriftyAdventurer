using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class ItemManager : MonoSingleton<ItemManager>
    {
        [SerializeField] private List<BaseItemData> _allItems = new ();
        private Dictionary<string, BaseItemData> _allItemsDictionary = new ();

        protected override void Awake()
        {
            foreach (var item in _allItems)
            {
                if (_allItemsDictionary.TryGetValue(item.Name, out var itemData))
                {
                    Debug.Log($"{itemData} and {item} has same name {item.Name}");
                    continue;
                }

                _allItemsDictionary.Add(item.Name, item);
            }
        }

        public BaseItemData GetBaseItemData(string itemName)
        {
            if (!_allItemsDictionary.TryGetValue(itemName, out var itemData))
            {
                throw new Exception($"there is no {itemName} in {nameof(_allItemsDictionary)} keys");
            }

            return itemData;
        }
        public BaseItem GetBaseItem(string itemName)
        {
            return GetBaseItemData(itemName).BaseItemPrefab;
        }
    }
}