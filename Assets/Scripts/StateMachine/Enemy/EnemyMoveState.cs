using UnityEngine;

public class EnemyMoveState : EnemyState
{
    public EnemyMoveState(Enemy enemy)
    {
        _enemy = enemy;
    }

    public override void Enter()
    {
        _enemy.StartMove();
    }

    public override void Update()
    {
        _enemy.MoveToTarget(Player.Instance.transform);
    }

    public override void Exit()
    {
        _enemy.EndMove();
    }
}