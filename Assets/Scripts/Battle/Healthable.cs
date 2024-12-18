using System;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Healthable : MonoBehaviour
{
    private Characteristics _characteristics;
    public float MaxHealth => _characteristics.MaxHealth;
    private float _health;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        _characteristics = GetComponent<Characteristics>();
        // _health = MaxHealth;
    }

    private void Start()
    {
        Debug.Log(MaxHealth);
        _health = MaxHealth;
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