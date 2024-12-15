using System;
using Unity.VisualScripting;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private GridItemData _itemData;
    public event Action OnItemGotten;

    public GridItemData GetItem()
    {
        OnItemGotten?.Invoke();
        return _itemData;
    }
}