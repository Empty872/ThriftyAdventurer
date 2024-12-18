using System;
using UnityEngine;

public class Enemy : Unit
{
    [SerializeField] private WeaponType _weaponType;
    public event Action<Enemy> OnDied;
    public static event Action<Enemy> OnAnyEnemyDied;

    private void OnEnable()
    {
        Healthable.OnDied += Healthable_OnDied;
    }

    private void Start()
    {
        _attackable.ChangeWeaponType(_weaponType);
    }

    private void Healthable_OnDied()
    {
        OnDied?.Invoke(this);
        OnAnyEnemyDied?.Invoke(this);
    }

    public override void ChangeBehaviorAfterKill()
    {
        Debug.Log("You have been defeated");
    }

    public void Activate()
    {
        _stateMachine.Initialize(new UnitMoveState(this, Player.Instance.transform, MovementMode.Attack));
    }
}