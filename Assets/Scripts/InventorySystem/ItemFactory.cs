using DefaultNamespace;
using UnityEngine;

public class ItemFactory : MonoSingleton<ItemFactory>
{
    [SerializeField] private Transform _inventoryItemsTransformParent;
    [SerializeField] private Transform _locationItemsTransformParent;
    public Transform InventoryItemsTransformParent => _inventoryItemsTransformParent;
    public Transform LocationItemsTransformParent => _locationItemsTransformParent;


    public BaseItem Create(BaseItem item, bool locationInventory = false)
    {
        var itemInstance = Instantiate(item, GetItemsTransformParent(locationInventory));
        itemInstance.gameObject.SetActive(false);
        return itemInstance;
    }

    public EquipmentItem Create(EquipmentItem item, int level = 1, bool locationInventory = false)
    {
        var itemInstance = Instantiate(item, GetItemsTransformParent(locationInventory));
        itemInstance.ChangeLevel(level);
        itemInstance.gameObject.SetActive(false);
        return itemInstance;
    }

    public BaseItem Create(UniversalItem item, bool locationInventory = false)
    {
        var itemInstance = Instantiate(item.BaseItem, GetItemsTransformParent(locationInventory));
        if (item.BaseItem.TryGetComponent(out EquipmentItem equipmentItem))
        {
            equipmentItem.ChangeLevel(item.Level);
        }

        itemInstance.gameObject.SetActive(false);
        return item.BaseItem;
    }

    public Transform GetItemsTransformParent(bool locationInventory)
    {
        return locationInventory ? _locationItemsTransformParent : _inventoryItemsTransformParent;
    }
}