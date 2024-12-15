public class PlayerStateMachine
{
    // public Player Player { get; private set; }
    public PlayerState CurrentState { get; private set; }
    public PlayerIdleState PlayerIdleState { get; private set; }
    // public PlayerAttackState PlayerAttackState { get; private set; }
    // public PlayerMoveState PlayerMoveState { get; private set; }

    public PlayerStateMachine(Player player)
    {
        PlayerIdleState = new PlayerIdleState(player);
        // PlayerAttackState = new PlayerAttackState(player);
        // PlayerMoveState = new PlayerMoveState(player);
    }

    public void Initialize(PlayerState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(PlayerState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}