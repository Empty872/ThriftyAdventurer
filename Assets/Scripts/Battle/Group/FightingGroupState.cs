using System.Linq;
using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class FightingGroupState : GroupState
    {
        private BattleStage _stage;

        public override void Update()
        {
            if (_stage.Enemies.Count == 0)
            {
                return;
            }

            foreach (var playerUnit in Group.PlayerUnits)
            {
                if (playerUnit.StateMachine.CurrentState != playerUnit.StateMachine.UnitIdleState)
                {
                    continue;
                }

                var closestEnemy = playerUnit.GetClosestEnemy(_stage.Enemies.Cast<Unit>().ToList());
                if (Vector3.Distance(playerUnit.transform.position, closestEnemy.transform.position) >
                    playerUnit.Characteristics.AttackRange)
                {
                    playerUnit.StateMachine.ChangeState(
                        UnitDynamicMoveState.DefaultCreate(playerUnit, closestEnemy.transform));
                }
                else
                {
                    playerUnit.StateMachine.ChangeState(UnitAttackState.DefaultCreate(playerUnit, closestEnemy.Healthable));
                }
            }
        }

        public override void Exit()
        {
            foreach (var playerUnit in Group.PlayerUnits)
            {
                playerUnit.EndMove();
            }
        }

        public FightingGroupState(GroupStateMachine group, BattleStage stage) : base(group)
        {
            _stage = stage;
        }
    }
}