using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using DefaultNamespace.Battle;
using DefaultNamespace.UI;
using UnityEngine;

public class ShopStage : Stage
{
    [SerializeField] private SerializedDictionary<int, UniversalItemChanceContainerChanceContainer> _possibleItems;
    [SerializeField] private SerializedDictionary<int, UniversalItemChanceContainer> _possiblePotions;
    // [SerializeField] private UniversalItemChanceContainer _potions;
    // private Dictionary<int, BaseItemData> _goods;

    public override void StartStage()
    {
        LevelGrid.Instance.ActivateLocationInventory();
        CompleteStage();
        ShopDrawer.Instance.OpenShop();
    }

    public override StageType GetStageType() => StageType.Shop;

    public override void Initialize(BiomeType biomeType)
    {
        base.Initialize(biomeType);
        InitGoods();
    }


    private void InitGoods()
    {
        var goods = new List<Product>();
        var shopLevel = Mathf.Clamp(GameController.Instance.CurrentStageSetIndex, _possibleItems.Keys.Min(),
            _possibleItems.Keys.Max());
        for (int i = 0; i < 5; i++)
        {
            var universalItem = _possibleItems[shopLevel].Dictionary.GetRandomElement().GetRandomUniversalItem();
            goods.Add(new Product(universalItem));
        }

        var potion = _possiblePotions[shopLevel].GetRandomUniversalItem();
        goods.Add(new Product(potion));

        ShopDrawer.Instance.Init(goods);
    }

    // public int GetLevelByStageSet()
    // {
    //     
    // }
}

public class Product
{
    public UniversalItem UniversalItem { get; private set; }
    // public BaseItem Item;
    // public int Level;
    // public int Cost;
    public Func<SuccessMessage> TryBuyFunction;

    public Product(UniversalItem universalItem)
    {
        UniversalItem = universalItem;
        TryBuyFunction = () => TryBuy(universalItem);
    }

    // public Product(EquipmentItem item, int level, int cost)
    // {
    //     Item = item.GetComponent<BaseItem>();
    //     Level = level;
    //     Cost = cost;
    //     TryBuyFunction = () => TryBuy(Item, cost);
    // }

    private SuccessMessage TryBuy(UniversalItem universalItem)
    {
        if (universalItem.Cost > MoneySystem.Instance.Money)
        {
            return SuccessMessage.NotEnoughMoneyCreate();
        }

        LevelGrid.Instance.TrySpawnGridItemInPlayerInventory(ItemFactory.Instance.Create(universalItem));
        MoneySystem.Instance.Money -= universalItem.Cost;
        return SuccessMessage.SuccessCreate();
    }
}