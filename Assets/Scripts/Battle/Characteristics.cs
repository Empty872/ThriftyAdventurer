using System;
using UnityEngine;
using UnityEngine.Serialization;


public class Characteristics : MonoBehaviour
{
    [SerializeField] protected float _baseAttack = 5;
    [SerializeField] protected float _baseMagicAttack = 5;
    [SerializeField] protected float _baseDefense = 5;
    [SerializeField] protected float _baseMagicDefense = 5;
    [SerializeField] protected float _baseAttackSpeed = 10;
    [SerializeField] protected float _baseSpeed = 4;
    [SerializeField] protected float _baseMaxHealth = 100;
    [SerializeField] protected float _baseAttackRange = 0.5f;
    public event Action OnChanged;

    public float Attack { get; protected set; }
    public float MagicAttack { get; protected set; }
    public float Defense { get; protected set; }
    public float MagicDefense { get; protected set; }
    public float AttackSpeed { get; protected set; }
    public float Speed { get; protected set; }
    public float MaxHealth { get; protected set; }
    public float AttackRange { get; protected set; }

    private readonly float _attackCooldownDividend = 30f;
    public float AttackCooldown => _attackCooldownDividend / AttackSpeed;

    private void Start()
    {
        UpdateCharacteristics();
    }

    public virtual void UpdateCharacteristics()
    {
        Attack = _baseAttack;
        MagicAttack = _baseMagicAttack;
        Defense = _baseDefense;
        MagicDefense = _baseMagicDefense;
        AttackSpeed = _baseAttackSpeed;
        Speed = _baseSpeed;
        MaxHealth = _baseMaxHealth;
        AttackRange = _baseAttackRange;
        InvokeOnChanged();
    }

    protected void InvokeOnChanged()
    {
        OnChanged?.Invoke();
    }
}