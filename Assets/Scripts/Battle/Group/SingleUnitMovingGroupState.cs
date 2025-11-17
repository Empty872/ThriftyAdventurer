using System;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class SingleUnitMovingGroupState : GroupState
    {
        private Unit _unit;
        private Transform _targetTransform;
        private const float STOP_DISTANCE = 0.1f;
        private float _speed = 5f;
        private Action _onReachTargetAction;


        public override void Enter()
        {
            _unit.StartMove();
            _unit.StateMachine.ChangeState(new UnitStaticMoveState(_unit,
                _targetTransform.position, _speed, STOP_DISTANCE,
                () =>
                {
                    _unit.StateMachine.ChangeState(_unit.StateMachine.UnitIdleState);
                    _onReachTargetAction?.Invoke();
                }));
        }

        public override void Exit()
        {
            _unit.EndMove();
        }

        public SingleUnitMovingGroupState(GroupStateMachine group, Unit unit, Transform target,
            Action onReachTargetAction) : base(group)
        {
            _unit = unit;
            _targetTransform = target;
            _onReachTargetAction = onReachTargetAction;
        }
    }
}