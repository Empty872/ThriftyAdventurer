using System;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Healthable : MonoBehaviour
{
    public Characteristics Characteristics { get; private set; }
    public float MaxHealth { get; private set; }
    private float _health;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        Characteristics = GetComponent<Characteristics>();
    }

    private void OnEnable()
    {
        Characteristics.OnChanged += Characteristics_OnChanged;
    }

    private void Characteristics_OnChanged()
    {
        ChangeMaxHp();
    }

    private void Start()
    {
        _health = MaxHealth;
        ChangeMaxHp();
    }

    private void ChangeMaxHp()
    {
        var modifier = Characteristics.MaxHealth / MaxHealth;
        MaxHealth = Characteristics.MaxHealth;
        _health *= modifier;
        OnHealthChanged?.Invoke(_health, MaxHealth);
    }

    public bool CanChangeMaxHp(float difHp)
    {
        return _health + difHp <= 0;
    }

    public void TakeDamage(float damage)
    {
        // _characteristics.ChangeCharacteristic(CharacteristicType.MaxHealth, -damage);
        _health -= damage;
        // Debug.Log($"{damage} {_health}");
        OnHealthChanged?.Invoke(_health, MaxHealth);
        if (_health <= 0) Die();
    }

    private void Die()
    {
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}