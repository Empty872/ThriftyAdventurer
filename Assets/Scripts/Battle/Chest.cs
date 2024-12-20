using System;
using Unity.VisualScripting;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private ItemData _itemData;
    public event Action OnItemGotten;

    public ItemData GetItem()
    {
        OnItemGotten?.Invoke();
        return _itemData;
    }

    public void SetItem(ItemData itemData)
    {
        _itemData = itemData;
    }
}