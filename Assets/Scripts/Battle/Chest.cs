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
            var item = ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(level), level, true).BaseItem;
            _items.Add(item);
        }

        var potionCount = chestData.PotionCountChance.GetRandomElement();
        var potions = chestData.PotionsChance.GetRandomElements(potionCount, true);

        foreach (var potion in potions)
        {
            _items.Add(ItemFactory.Instance.Create(potion));
        }

        _money = UnityEngine.Random.Range(chestData.MoneyMin, chestData.MoneyMax);
    }
}