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
    [FormerlySerializedAs("_characteristics")] [SerializeField] private UniversalCharacteristicsStruct characteristicsStruct;
    public string Name => _name;
    public int Cost => _cost;
    public int MinMoney => _minMoney;
    public int MaxMoney => _maxMoney;
    public WeaponType WeaponType => _weaponType;

    public UniversalCharacteristicsStruct CharacteristicsStruct => characteristicsStruct;
}