using System;
using UnityEngine;

public class UnitAttackState : UnitState
{
    private Healthable _target;
    private Action _onEnemyDeathAction;


    public override void Update()
    {
        if (_target == null)
        {
            _onEnemyDeathAction?.Invoke();
            return;
        }

        _unit.RotateToTarget(_target.transform.position);
        TryAttack(_target);
    }

    public UnitAttackState(Unit unit, Healthable target, Action onEnemyDeathAction) : base(unit)
    {
        _target = target;
        _onEnemyDeathAction = onEnemyDeathAction;
    }

    private void TryAttack(Healthable target)
    {
        if (Vector3.Distance(_unit.transform.position, target.transform.position) > _unit.Characteristics.AttackRange)
        {
            _unit.StateMachine.ChangeState(new UnitDynamicMoveState(_unit, target.transform,
                _unit.Characteristics.Speed, _unit.Characteristics.AttackRange,
                () => _unit.StateMachine.ChangeState(this)));
        }

        _unit.Attackable.TryAttack(target);
    }

    public static UnitAttackState DefaultCreate(Unit unit)
    {
        var target = unit.GetClosestEnemy().Healthable;
        return DefaultCreate(unit, target);
    }

    public static UnitAttackState DefaultCreate(Unit unit, Healthable target)
    {
        Action onEnemyDeathAction = GetOnEnemyDeathAction;
        return new UnitAttackState(unit, target, onEnemyDeathAction);

        void GetOnEnemyDeathAction()
        {
            var closestEnemy = unit.GetClosestEnemy();
            if (closestEnemy is null)
            {
                unit.StateMachine.ChangeState(unit.StateMachine.UnitIdleState);
            }
            else
            {
                unit.StateMachine.ChangeState(UnitClosestEnemyDynamicMoveState.DefaultCreate(unit));
            }
        }
    }
}