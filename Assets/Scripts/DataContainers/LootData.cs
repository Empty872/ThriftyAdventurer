using AYellowpaper.SerializedCollections;
using DefaultNamespace.DataContainers;
using UnityEngine;

[CreateAssetMenu(fileName = "LootData", menuName = "ScriptableObjects/LootData")]
public class LootData : ScriptableObject
{
    [SerializeField] private SerializedDictionary<int, int> _lootCountChances;
    [SerializeField] private SerializedDictionary<UniversalItem, int> _itemsChances;
    [SerializeField] private bool _canLootSame;
    [SerializeField] private int _moneyMin;
    [SerializeField] private int _moneyMax;
    public SerializedDictionary<int, int> LootCountChances => _lootCountChances;
    public SerializedDictionary<UniversalItem, int> ItemsChances => _itemsChances;
    public bool CanLootSame => _canLootSame;
    public int MoneyMin => _moneyMin;
    public int MoneyMax => _moneyMax;
}