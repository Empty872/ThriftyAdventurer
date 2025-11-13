using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "ChestData", menuName = "ScriptableObjects/ChestData")]
public class ChestData : ScriptableObject
{
    [SerializeField] private ChestType _chestType;
    [SerializeField] private int _moneyMin;
    [SerializeField] private int _moneyMax;
    [SerializeField] private int _itemsCount;
    [SerializeField] private SerializedDictionary<int, int> _levelChance;
    [SerializeField] private SerializedDictionary<int, float> _potionCountChance;
    [SerializeField] private SerializedDictionary<BaseItem, float> _potionsChance;
    public ChestType ChestType => _chestType;
    public int MoneyMin => _moneyMin;
    public int MoneyMax => _moneyMax;
    public int ItemsCount => _itemsCount;
    public SerializedDictionary<int, int> LevelChance => _levelChance;
    public SerializedDictionary<int, float> PotionCountChance => _potionCountChance;
    public SerializedDictionary<BaseItem, float> PotionsChance => _potionsChance;
}