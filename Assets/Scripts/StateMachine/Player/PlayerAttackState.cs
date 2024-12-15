using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private Enemy _enemy;

    public PlayerAttackState(Player player, Enemy enemy)
    {
        _player = player;
        _enemy = enemy;
    }


    public override void Update()
    {
        if (_enemy == null)
        {
            _player.ChangeBehaviorAfterKill();
            return;
        }

        _player.RotateToTarget(_enemy.transform.position);
        _player.TryAttack(_enemy);
        Debug.Log(_enemy);
    }
}