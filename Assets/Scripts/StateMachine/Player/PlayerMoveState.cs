using UnityEngine;

public class PlayerMoveState : PlayerState
{
    private Transform _target;
    private MovementMode _mode;

    public PlayerMoveState(Player player, Transform target, MovementMode mode)
    {
        _player = player;
        _target = target;
        _mode = mode;
    }

    public override void Enter()
    {
        _player.StartMove();
    }

    public override void Update()
    {
        Debug.Log(_mode);
        _player.MoveToTarget(_target, _mode);
    }

    public override void Exit()
    {
        _player.EndMove();
    }
}