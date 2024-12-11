public class PlayerChangeStageState : PlayerState
{

    public PlayerChangeStageState(Player player)
    {
        _player = player;
    }

    public override void Update()
    {
        _player.MoveToTarget();
    }
}