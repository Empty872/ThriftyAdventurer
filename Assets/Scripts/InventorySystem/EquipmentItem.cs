using UnityEngine;

[RequireComponent(typeof(BaseItem))]
public class EquipmentItem : MonoBehaviour
{
    [SerializeField] private EquipmentItemData _equipmentEquipmentItemData;
    public int Level { get; private set; } = 1;
    public EquipmentItemData EquipmentItemData => _equipmentEquipmentItemData;
    public bool IsSelected { get; private set; }
    public BaseItem BaseItem { get; private set; }
    public ItemCharacteristics Characteristics => _equipmentEquipmentItemData.LevelCharacteristics[Level];

    private void Awake()
    {
        BaseItem = GetComponent<BaseItem>();
    }
    public bool TryMerge(EquipmentItem item)
    {
        if (item._equipmentEquipmentItemData != _equipmentEquipmentItemData || item.Level != Level) return false;
        ChangeLevel(Level + 1);

        Destroy(item.gameObject);
        return true;
    }

    public void ChangeLevel(int newLevel)
    {
        Level = newLevel;
        BaseItem.Visualise(DataHolder.Instance.GetGridItemColor(Level));
    }
}