public class PlayerStateMachine
{
    // public Player Player { get; private set; }
    public PlayerState CurrentState { get; private set; }
    public PlayerBattleState PlayerBattleState { get; private set; }
    public PlayerChangeStageState PlayerChangeStageState { get; private set; }

    public PlayerStateMachine(Player player)
    {
        PlayerBattleState = new PlayerBattleState(player);
        PlayerChangeStageState = new PlayerChangeStageState(player);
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