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

                playerUnit.StateMachine.ChangeState(UnitClosestEnemyDynamicMoveState.DefaultCreate(playerUnit));
            }
        }

        public FightingGroupState(GroupStateMachine group, BattleStage stage) : base(group)
        {
            _stage = stage;
        }
    }
}