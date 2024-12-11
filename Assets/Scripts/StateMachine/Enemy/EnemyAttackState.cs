public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(Enemy enemy)
    {
        _enemy = enemy;
    }

    public override void Update()
    {
        _enemy.TryAttack();
    }

}