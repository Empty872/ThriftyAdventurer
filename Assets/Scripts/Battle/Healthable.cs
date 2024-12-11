using System;
using UnityEngine;

public class Healthable : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    private float _health;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Start()
    {
        _health = _maxHealth;
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;
        OnHealthChanged?.Invoke(_health, _maxHealth);
        if (_health <= 0) Die();
    }

    private void Die()
    {
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}