using System;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Healthable : MonoBehaviour
{
    private Characteristics _characteristics;
    public float MaxHealth
    {
        get;
        private set;
        // get { return _characteristics.MaxHealth; }
    }
    private float _health;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        _characteristics = GetComponent<Characteristics>();
        // _health = MaxHealth;
    }

    private void OnEnable()
    {
        _characteristics.OnChanged += Characteristics_OnChanged;
    }

    private void Characteristics_OnChanged()
    {
        ChangeMaxHp();
    }

    private void Start()
    {
        _health = MaxHealth;
    }

    private void ChangeMaxHp()
    {
        var dif = _characteristics.MaxHealth - MaxHealth;
        MaxHealth = _characteristics.MaxHealth;
        _health += dif;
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