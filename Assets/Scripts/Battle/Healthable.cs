using System;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Healthable : MonoBehaviour
{
    public Characteristics Characteristics { get; private set; }
    public event Action OnDied;

    private void Awake()
    {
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