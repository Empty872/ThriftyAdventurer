using UnityEngine;

public class ItemFactory : MonoSingleton<ItemFactory>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // [SerializeField] private Transform _itemPrefab;
    [SerializeField] private Transform _itemTransformParent;


    public BaseItem Create(BaseItem item)
    {
        var itemInstance = Instantiate(item, _itemTransformParent);
        // itemInstance.Initialise(item.ItemData);
        itemInstance.gameObject.SetActive(false);
        return itemInstance;
    }

    public EquipmentItem Create(EquipmentItem item, int level = 1)
    {
        var itemInstance = Instantiate(item, _itemTransformParent);
        // itemInstance.GetComponent<BaseItem>().Initialise(item.EquipmentItemData, level);
        itemInstance.ChangeLevel(level);
        itemInstance.gameObject.SetActive(false);
        return itemInstance;
    }
}