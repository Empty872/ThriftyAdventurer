using System;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
[RequireComponent(typeof(Unit))]
public class Healthable : MonoBehaviour
{
    public Unit Unit { get; private set; }
    public Characteristics Characteristics { get; private set; }
    public event Action OnDied;

    private void Awake()
    {
        Unit = GetComponent<Unit>();
        Characteristics = GetComponent<Characteristics>();
    }

    public void TakeDamage(float damage)
    {
        Characteristics.Health -= damage;
        if (Characteristics.Health <= 0) Die();
    }

    private void Die()
    {
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}