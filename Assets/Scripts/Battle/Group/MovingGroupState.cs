using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class MovingGroupState : GroupState
    {
        private Transform _targetTransform;
        private Dictionary<PlayerUnit, Vector3> _unitsTargetTransform = new();
        private const float STOP_DISTANCE = 0.1f;
        private float _speed = 5f;
        private Action _onReachTargetAction;


        public override void Enter()
        {
            foreach (var playerUnit in Group.PlayerUnits)
            {
                playerUnit.StartMove();
            }

            var groupDistanceToTarget = _targetTransform.position - Group.GroupPoint.position;
            foreach (var tuple in Group.UnitsToGroupSlots)
            {
                tuple.Key.StateMachine.ChangeState(new UnitStaticMoveState(tuple.Key,
                    tuple.Value.transform.position + groupDistanceToTarget, _speed, STOP_DISTANCE,
                    () => tuple.Key.StateMachine.ChangeState(tuple.Key.StateMachine.UnitIdleState)));
                _unitsTargetTransform.Add(tuple.Key, tuple.Value.transform.position + groupDistanceToTarget);
            }
        }


        public override void Update()
        {
            var groupPosition = Group.GroupPoint.position;
            var targetPosition = _targetTransform.position;
            if (Vector3.Distance(groupPosition, targetPosition) > STOP_DISTANCE)
            {
                var groupMoveDirection = (targetPosition - groupPosition).normalized;
                Group.GroupPoint.position += _speed * Time.deltaTime * groupMoveDirection;
            }
            else
            {
                if (_unitsTargetTransform.Keys.Any(unit => unit.StateMachine.CurrentState is UnitMoveState))
                {
                    return;
                }

                _onReachTargetAction?.Invoke();
                _stateMachine.ChangeState(_stateMachine.IdleGroupState);
            }
        }

        public override void Exit()
        {
            foreach (var playerUnit in Group.PlayerUnits)
            {
                playerUnit.EndMove();
            }
        }

        public MovingGroupState(GroupStateMachine group, Transform targetTransform, Action onReachTargetAction) :
            base(group)
        {
            _targetTransform = targetTransform;
            _onReachTargetAction = onReachTargetAction;
        }
    }
}