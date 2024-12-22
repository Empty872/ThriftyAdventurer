using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private List<Item> _items = new();
    private float _money;
    public event Action OnItemsGotten;

    public List<Item> GetItems()
    {
        OnItemsGotten?.Invoke();
        return _items;
    }

  

    public void Initialize(ChestData chestData)
    {
        while (_items.Count < chestData.ItemsCount)
        {
            var level = chestData.LevelChance.GetRandomElement();
            var item = ItemFactory.Instance.Create(DataHolder.Instance.GetRandomItem(level), level);
            Debug.Log(item);
            _items.Add(item);
        }

        _money = UnityEngine.Random.Range(chestData.MoneyMin, chestData.MoneyMax);
    }
}