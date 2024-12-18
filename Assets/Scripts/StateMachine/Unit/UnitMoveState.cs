using UnityEngine;

public class UnitMoveState : UnitState
{
    private Transform _target;
    private MovementMode _mode;

    public UnitMoveState(Unit unit, Transform target, MovementMode mode)
    {
        _unit = unit;
        _target = target;
        _mode = mode;
    }

    public override void Enter()
    {
        _unit.StartMove();
    }

    public override void Update()
    {
        Debug.Log(_mode);
        _unit.MoveToTarget(_target, _mode);
    }

    public override void Exit()
    {
        _unit.EndMove();
    }
}