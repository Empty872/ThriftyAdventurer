using System;
using System.Linq;
using DefaultNamespace;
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
        // Action onEnemyDeathAction = GetStateAfterEnemyDeath;
        var target = GetClosestEnemy(unit).Healthable;
        return DefaultCreate(unit, target);
    }
    public static UnitAttackState DefaultCreate(Unit unit, Healthable target)
    {
        Action onEnemyDeathAction = GetStateAfterEnemyDeath;
        return new UnitAttackState(unit, target, onEnemyDeathAction);

        void GetStateAfterEnemyDeath()
        {
            var enemies = ((BattleStage)GameController.Instance.CurrentStage).Enemies.Count;
            if (enemies == 0)
            {
                unit.StateMachine.ChangeState(unit.StateMachine.UnitIdleState);
            }
            else
            {
                unit.StateMachine.ChangeState(UnitDynamicMoveState.DefaultCreate(unit, GetClosestEnemy(unit).transform));
            }
        }
    }
    private static Unit GetClosestEnemy(Unit unit)
    {
        var type = unit.GetType();
        if (type == typeof(PlayerUnit))
        {
            return unit.GetClosestEnemy(
                ((BattleStage)(GameController.Instance.CurrentStage)).Enemies.Cast<Unit>().ToList());
        }

        if (type == typeof(Enemy))
        {
            return unit.GetClosestEnemy(PlayerUnitsController.Instance.PlayerUnits.Cast<Unit>().ToList());
        }

        throw new Exception($"There is no logic for {type}");
    }
}