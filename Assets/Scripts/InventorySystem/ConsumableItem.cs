using System;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(BaseItem))]
public class ConsumableItem : MonoBehaviour
{
    [SerializeField] private ConsumableItemData _counsumableItemData;
    public ConsumableItemData ConsumableItemData => _counsumableItemData;
    public BaseItem BaseItem { get; private set; }
    private void Awake()
    {
        BaseItem = GetComponent<BaseItem>();
    }
}