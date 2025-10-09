using System;

public class UnitClosestEnemyDynamicMoveState : UnitMoveState
{
    public override void Update()
    {
        var target = _unit.GetClosestEnemy();
        if (target == null)
        {
            _unit.StateMachine.ChangeState(_unit.StateMachine.UnitIdleState);
            return;
        }

        MoveToTarget(target.transform.position);
    }

    public UnitClosestEnemyDynamicMoveState(Unit unit, float speed, float stopDistance,
        Action onReachTargetAction) : base(unit, speed, stopDistance, onReachTargetAction)
    {
    }

    public static UnitClosestEnemyDynamicMoveState DefaultCreate(Unit unit)
    {
        return new UnitClosestEnemyDynamicMoveState(unit, unit.Characteristics.Speed,
            unit.Characteristics.AttackRange,
            () => unit.StateMachine.ChangeState(UnitClosestEnemyAttackState.DefaultCreate(unit)));
    }
}