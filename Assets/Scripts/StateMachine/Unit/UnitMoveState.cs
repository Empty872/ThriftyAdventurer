using System;
using UnityEngine;

public abstract class UnitMoveState : UnitState
{
    protected const float ROTATION_SPEED = 10f;
    protected float _speed;
    protected float _stopDistance;
    protected Action _onReachTargetAction;


    public override void Enter()
    {
        _unit.StartMove();
    }

    public override void Exit()
    {
        _unit.EndMove();
    }

    protected UnitMoveState(Unit unit, float speed, float stopDistance, Action onReachTargetAction) : base(unit)
    {
        _speed = speed;
        _stopDistance = stopDistance;
        _onReachTargetAction = onReachTargetAction;
    }

    protected void MoveToTarget(Vector3 targetPoint)
    {
        var moveDirection = (targetPoint - _unit.transform.position).normalized;
        if (Vector3.Distance(_unit.transform.position, targetPoint) > _stopDistance)
        {
            RotateToTarget(moveDirection);
            _unit.transform.position += moveDirection * (_speed * Time.deltaTime);
        }
        else
        {
            _onReachTargetAction?.Invoke();
        }
    }

    protected void RotateToTarget(Vector3 moveDirection)
    {
        _unit.transform.forward =
            Vector3.Slerp(_unit.transform.forward, moveDirection, ROTATION_SPEED * Time.deltaTime);
    }
}