using System;
using System.Collections.Generic;
using DefaultNamespace.Battle;
using DefaultNamespace.UI;

public class ShopStage : Stage
{
    private Dictionary<int, BaseItemData> _goods;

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
            goods.Add(new Product(DataHolder.Instance.GetRandomEquipmentItem(), 1, 10));
        }

        ShopDrawer.Instance.Init(goods, CompleteStage);
    }
}

public class Product
{
    public BaseItem Item;
    public int Level;
    public int Cost;
    public Func<SuccessMessage> TryBuyFunction;

    public Product(BaseItem item, int level, int cost)
    {
        Item = item;
        Level = level;
        Cost = cost;
        TryBuyFunction = () => TryBuy(item, cost);
    }

    public Product(EquipmentItem item, int level, int cost)
    {
        Item = item.GetComponent<BaseItem>();
        Level = level;
        Cost = cost;
        TryBuyFunction = () => TryBuy(Item, cost);
    }

    private SuccessMessage TryBuy(BaseItem item, int cost)
    {
        if (cost > MoneySystem.Instance.Money)
        {
            return SuccessMessage.NotEnoughMoneyCreate();
        }

        LevelGrid.Instance.TrySpawnGridItemInPlayerInventory(ItemFactory.Instance.Create(item));
        MoneySystem.Instance.Money -= cost;
        return SuccessMessage.SuccessCreate();
    }
}