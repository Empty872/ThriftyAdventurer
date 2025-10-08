namespace DefaultNamespace.Battle
{
    public abstract class GroupState : State
    {
        // protected GroupStateMachine _stateMachine;
        protected GroupStateMachine _stateMachine;
        protected Group Group => _stateMachine.Group;

        public GroupState(GroupStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }
    }
}