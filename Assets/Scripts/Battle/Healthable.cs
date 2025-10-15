using System;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public class Healthable : MonoBehaviour
{
    public Unit Unit { get; private set; }
    public event Action OnDied;

    private void Awake()
    {
        Unit = GetComponent<Unit>();
    }

    public void TakeDamage(float damage)
    {
        Unit.Characteristics.Health -= damage;
        if (Unit.Characteristics.Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}