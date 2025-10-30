using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private List<BaseItem> _items = new();
    private float _money;
    public event Action OnItemsGotten;

    public List<BaseItem> GetItems()
    {
        OnItemsGotten?.Invoke();
        return _items;
    }


    public void Initialize(ChestData chestData)
    {
        while (_items.Count < chestData.ItemsCount)
        {
            var level = chestData.LevelChance.GetRandomElement();
            var item = ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(level), level).BaseItem;
            _items.Add(item);
        }

        foreach (var potionChance in chestData.PotionsChance)
        {
            if (UnityEngine.Random.Range(0, 1) < potionChance.Key)
            {
                var item = ItemFactory.Instance.Create(potionChance.Value);
                _items.Add(item);
            }
        }

        _money = UnityEngine.Random.Range(chestData.MoneyMin, chestData.MoneyMax);
    }
}