using System;
using System.Linq;
using DefaultNamespace;
using UnityEngine;

public class Enemy : Unit
{
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private int _moneyForDeathMin;
    [SerializeField] private int _moneyForDeathMax;
    public event Action<Enemy> OnDied;
    public static event Action<Enemy> OnAnyEnemyDied;

    private void OnEnable()
    {
        Healthable.OnDied += Healthable_OnDied;
    }

    private void Start()
    {
        Attackable.ChangeWeaponType(_weaponType);
    }

    private void Healthable_OnDied()
    {
        var moneyForDeath = UnityEngine.Random.Range(_moneyForDeathMin, _moneyForDeathMax + 1);
        MoneySystem.Instance.Money += moneyForDeath;
        OnDied?.Invoke(this);
        OnAnyEnemyDied?.Invoke(this);
    }

    public override void ChangeBehaviorAfterKill()
    {
        Debug.Log("You have been defeated");
    }

    public override Unit GetClosestEnemy()
    {
        return GetClosestEnemy(PlayerUnitsController.Instance.PlayerUnits.Where(unit => unit != null).Cast<Unit>()
            .ToList());
    }

    public void Activate()
    {
        StateMachine.Initialize(UnitClosestEnemyDynamicMoveState.DefaultCreate(this));
    }

    public override UnitType GetUnitType() => UnitType.Enemy;
}