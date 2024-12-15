using UnityEngine;

public class PlayerMoveState : PlayerState
{
    private Transform _target;

    public PlayerMoveState(Player player, Transform target)
    {
        _player = player;
        _target = target;
    }

    public override void Enter()
    {
        _player.StartMove();
    }

    public override void Update()
    {
        _player.MoveToTarget(_target);
    }

    public override void Exit()
    {
        _player.EndMove();
    }
}