using UnityEngine;

[CreateAssetMenu(fileName = "ItemCharacteristics", menuName = "ScriptableObjects/ItemCharacteristics")]
public class ItemCharacteristics : ScriptableObject
{
    [SerializeField] private float _attack;
    [SerializeField] private float _magicAttack;
    [SerializeField] private float _defense;
    [SerializeField] private float _magicDefense;
    [SerializeField] private float _attackSpeed;
    [SerializeField] private float _speed;
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _attackRange;
    public float Attack => _attack;
    public float MagicAttack => _magicAttack;
    public float Defense => _defense;
    public float MagicDefense => _magicDefense;
    public float AttackSpeed => _attackSpeed;
    public float Speed => _speed;
    public float MaxHealth => _maxHealth;
    public float AttackRange => _attackRange;
}