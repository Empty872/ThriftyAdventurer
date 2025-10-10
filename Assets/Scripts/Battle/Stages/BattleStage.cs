using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleStage : Stage
{
    private List<Enemy> _enemies = new();
    [SerializeField] private Collider _enemiesZone;
    public List<Enemy> Enemies => _enemies;

    private void Enemy_OnDied(Enemy enemy)
    {
        _enemies.Remove(enemy);
        if (_enemies.Count == 0) CompleteStage();
    }

    public override void StartStage()
    {
        foreach (var enemy in Enemies)
        {
            enemy.Activate();
        }
    }

    public override StageType GetStageType() => StageType.Battle;

    public override void Initialize()
    {
        Initialize(GameController.Instance.CurrentStageIndex);
    }

    public void Initialize(int totalCost)
    {
        var enemiesCosts = DataHolder.Instance.EnemiesCosts;
        while (totalCost > 0)
        {
            var cost = enemiesCosts.Where(cost => cost <= totalCost).ToList().GetRandomElement();
            var enemy = EnemyFactory.Instance.Create(GetRandomPositionForEnemy(), cost);
            _enemies.Add(enemy);
            enemy.OnDied += Enemy_OnDied;
            totalCost -= cost;
        }
    }


    private Vector3 GetRandomPositionForEnemy() => _enemiesZone.bounds.GetRandomPoint();
}