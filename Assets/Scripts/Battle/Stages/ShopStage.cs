using System;
using System.Collections.Generic;
using DefaultNamespace.Battle;
using DefaultNamespace.UI;

public class ShopStage : Stage
{
    private Dictionary<int, ItemData> _goods;

    public override void StartStage()
    {
        ShopDrawer.Instance.Show();
        LevelGrid.Instance.EnableTemporaryGridSystem();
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
        for (int i = 0; i < 6; i++)
        {
            goods.Add(new Product(DataHolder.Instance.GetRandomItem(), 1, 0));
        }

        ShopDrawer.Instance.Init(goods, CompleteStage);
    }
}

public class Product
{
    public ItemData ItemData;
    public int Level;
    public int Cost;
    public Func<SuccessMessage> TryBuyFunction;

    public Product(ItemData itemData, int level, int cost)
    {
        ItemData = itemData;
        Level = level;
        Cost = cost;
        TryBuyFunction = () => TryBuy(itemData, cost);
    }

    private SuccessMessage TryBuy(ItemData itemData, int cost)
    {
        if (cost > MoneySystem.Instance.Money)
        {
            return SuccessMessage.NotEnoughMoneyCreate();
        }

        LevelGrid.Instance.TrySpawnGridItemInPlayerInventory(ItemFactory.Instance.Create(itemData));
        MoneySystem.Instance.Money -= cost;
        return SuccessMessage.SuccessCreate();
    }
}