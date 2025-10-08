namespace DefaultNamespace.Battle
{
    public class GroupStateMachine
    {
        public IdleGroupState IdleGroupState { get; private set; }
        public GroupState CurrentState { get; private set; }
        public Group Group { get; private set; }

        public void Initialize(GroupState startState)
        {
            CurrentState = startState;
            CurrentState.Enter();
        }

        public void ChangeState(GroupState newState)
        {
            CurrentState.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        public GroupStateMachine(Group group)
        {
            IdleGroupState = new IdleGroupState(this);
            Group = group;
        }
    }
}