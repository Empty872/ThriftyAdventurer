using System;
using UnityEngine;

[RequireComponent(typeof(BaseItem))]
public class EquipmentItem : MonoBehaviour
{
    [SerializeField] private EquipmentItemData _equipmentEquipmentItemData;
    [SerializeField] private EquipmentItem _prefab;
    public int Level { get; private set; } = 1;
    public EquipmentItemData EquipmentItemData => _equipmentEquipmentItemData;
    public EquipmentItem Prefab => _prefab;
    public bool IsSelected { get; private set; }
    public BaseItem BaseItem { get; private set; }
    public ItemCharacteristics Characteristics => _equipmentEquipmentItemData.LevelCharacteristics[Level];
    public event Action<int, int> OnLevelChanged;

    private void Awake()
    {
        BaseItem = GetComponent<BaseItem>();
    }

    public bool CanMerge(EquipmentItem item)
    {
        if (item._equipmentEquipmentItemData != _equipmentEquipmentItemData || item.Level != Level) return false;
        return true;
    }

    public void Merge(EquipmentItem item)
    {
        ChangeLevel(Level + 1);
        Destroy(item.gameObject);
    }

    public bool TryMerge(EquipmentItem item)
    {
        if (item._equipmentEquipmentItemData != _equipmentEquipmentItemData || item.Level != Level) return false;
        ChangeLevel(Level + 1);
        Destroy(item.gameObject);
        BaseItem.OnAnyItemPlacedInvoke(new BaseItem.GridItemMovedEventArgs()
        {
            FromGridPosition = BaseItem.LastGridPosition,
            FromGridSystem = BaseItem.LastGridSystem,
            ToGridPosition = BaseItem.LastGridPosition,
            ToGridSystem = BaseItem.LastGridSystem,
            ItemData = BaseItem.ItemData,
        });
        return true;
    }

    public void ChangeLevel(int newLevel)
    {
        var oldLevel = Level;
        Level = newLevel;
        BaseItem.Visualise(DataHolder.Instance.GetGridItemColor(Level));
        OnLevelChanged?.Invoke(oldLevel, Level);
    }
}