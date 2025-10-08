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
        }


        public override void Update()
        {
            var playerUnitPosition = _unit.transform.position;
            var targetPosition = _targetTransform.position;
            var moveDirection = (targetPosition - playerUnitPosition).normalized;
            if (Vector3.Distance(playerUnitPosition, targetPosition) > STOP_DISTANCE)
            {
                _unit.transform.position += _speed * Time.deltaTime * moveDirection;
            }
            else
            {
                _onReachTargetAction?.Invoke();
                _stateMachine.ChangeState(_stateMachine.IdleGroupState);
            }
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