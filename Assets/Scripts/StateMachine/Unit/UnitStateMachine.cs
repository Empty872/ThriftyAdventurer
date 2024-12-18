public class UnitStateMachine
{
    public UnitState CurrentState { get; private set; }
    public UnitIdleState UnitIdleState { get; private set; }

    public UnitStateMachine(Unit unit)
    {
        UnitIdleState = new UnitIdleState(unit);
    }

    public void Initialize(UnitState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(UnitState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}