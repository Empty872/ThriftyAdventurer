using System;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public class Healthable : MonoBehaviour
{
    public Unit Unit { get; private set; }
    public event Action OnDied;
    public static event Action<Unit> OnAnyDied;
    private const float DEF_MODIFIER = 1f / 20;

    private void Awake()
    {
        Unit = GetComponent<Unit>();
    }

    public void TakeDamage(float damage, bool isMagic)
    {
        var isEvaded = UnityEngine.Random.Range(0, 1f) < Unit.Characteristics.EvasionChance / 100;
        if (isEvaded)
        {
            return;
        }

        var defense = isMagic ? Unit.Characteristics.MagicDefense : Unit.Characteristics.Defense;
        var finalDamage = damage / (1 + defense * DEF_MODIFIER);
        Unit.Characteristics.Health -= finalDamage;
        if (Unit.Characteristics.Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        OnDied?.Invoke();
        OnAnyDied?.Invoke(Unit);
        if (Unit is PlayerUnit playerUnit)
        {
            playerUnit.ThrowEquipment();
        }

        Destroy(gameObject);
    }
}