public class PlayerBattleState : PlayerState
{
    public PlayerBattleState(Player player)
    {
        _player = player;
    }

    public override void Enter()
    {
        _player.TryChangeEnemy();
    }

    public override void Update()
    {
        _player.RotateToCurrentEnemy();
        _player.TryAttack();
    }
}