using System;
using UnityEngine;

public class UnitStaticMoveState : UnitMoveState
{
    private Vector3 _target;

    public override void Update()
    {
        MoveToTarget(_target);
    }

    public UnitStaticMoveState(Unit unit, Vector3 target, float speed, float stopDistance, Action onReachTargetAction) :
        base(unit, speed, stopDistance, onReachTargetAction)
    {
        _target = target;
    }
}