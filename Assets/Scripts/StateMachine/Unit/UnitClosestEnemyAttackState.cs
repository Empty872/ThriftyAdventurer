using UnityEngine;

public class UnitClosestEnemyAttackState : UnitState
{
    public override void Update()
    {
        var target = _unit.GetClosestEnemy();
        if (target == null)
        {
            _unit.StateMachine.ChangeState(_unit.StateMachine.UnitIdleState);
            return;
        }

        _unit.RotateToTarget(target.transform.position);
        TryAttack(target);
    }

    public UnitClosestEnemyAttackState(Unit unit) : base(unit)
    {
    }

    private void TryAttack(Unit target)
    {
        if (Vector3.Distance(_unit.transform.position, target.transform.position) > _unit.Characteristics.AttackRange)
        {
            _unit.StateMachine.ChangeState(UnitClosestEnemyDynamicMoveState.DefaultCreate(_unit));
        }

        _unit.Attackable.TryAttack(target.Healthable);
    }

    public static UnitClosestEnemyAttackState DefaultCreate(Unit unit)
    {
        return new UnitClosestEnemyAttackState(unit);
    }
}