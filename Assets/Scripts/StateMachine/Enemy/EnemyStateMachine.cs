public class EnemyStateMachine
{
    // public Player Player { get; private set; }
    public EnemyState CurrentState { get; private set; }
    public EnemyMoveState EnemyMoveState { get; private set; }
    public EnemyIdleState EnemyIdleState { get; private set; }
    public EnemyAttackState EnemyAttackState { get; private set; }

    public EnemyStateMachine(Enemy enemy)
    {
        EnemyMoveState = new EnemyMoveState(enemy);
        EnemyIdleState = new EnemyIdleState(enemy);
        EnemyAttackState = new EnemyAttackState(enemy);
    }

    public void Initialize(EnemyState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(EnemyState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}