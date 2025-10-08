public class UnitStateMachine
{
    public UnitState CurrentState { get; private set; }
    public UnitIdleState UnitIdleState { get; private set; }
    public Unit Unit { get; private set; }

    public UnitStateMachine(Unit unit)
    {
        UnitIdleState = new UnitIdleState(unit);
        Unit = unit;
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