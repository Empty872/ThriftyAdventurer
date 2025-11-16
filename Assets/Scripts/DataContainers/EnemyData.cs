using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/EnemyData")]
public class EnemyData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private int _cost;
    [SerializeField] private int _minMoney;
    [SerializeField] private int _maxMoney;
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private bool _showShield;
    [SerializeField] private UniversalCharacteristicsStruct _characteristics;
    [SerializeField] private LootData _lootData;
    public string Name => _name;
    public int Cost => _cost;
    public int MinMoney => _minMoney;
    public int MaxMoney => _maxMoney;
    public WeaponType WeaponType => _weaponType;
    public bool ShowShield => _showShield;

    public UniversalCharacteristicsStruct CharacteristicsStruct => _characteristics;
    public LootData LootData => _lootData;
}