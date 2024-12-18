using System;
using Unity.VisualScripting;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    public event Action OnItemGotten;

    public ItemData GetItem()
    {
        OnItemGotten?.Invoke();
        return _itemData;
    }
}