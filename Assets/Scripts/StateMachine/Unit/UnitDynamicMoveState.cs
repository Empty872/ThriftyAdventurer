using System;
using UnityEngine;

public class UnitDynamicMoveState : UnitMoveState
{
    private Transform _target;
    
    public override void Enter()
    {
        _unit.StartMove();
    }

    public override void Update()
    {
        MoveToTarget(_target.position);
    }
    public UnitDynamicMoveState(Unit unit, Transform target, float speed, float stopDistance, Action onReachTargetAction) : base(unit, speed, stopDistance, onReachTargetAction)
    {
        _target = target;
    }

    public static UnitDynamicMoveState DefaultCreate(Unit unit, Transform target)
    {
        return new UnitDynamicMoveState(unit, target, unit.Characteristics.Speed, unit.Characteristics.AttackRange,
            () => unit.StateMachine.ChangeState(UnitAttackState.DefaultCreate(unit)));
    }
}