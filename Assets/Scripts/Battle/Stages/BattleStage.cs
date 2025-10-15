using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;

public class BattleStage : Stage
{
    private List<Enemy> _enemies = new();
    private BiomeType _biomeType;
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
        _biomeType = GameController.Instance.BiomeType;
        Initialize(GameController.Instance.CurrentStageIndex);
    }

    public void Initialize(int totalCost)
    {
        var enemiesCosts = DataHolder.Instance.GetEnemiesCosts(_biomeType);
        while (totalCost > 0)
        {
            var cost = enemiesCosts.Where(cost => cost <= totalCost).ToList().GetRandomElement();
            var enemy = EnemyFactory.Instance.Create(GetRandomPositionForEnemy(), _biomeType, cost);
            _enemies.Add(enemy);
            enemy.OnDied += Enemy_OnDied;
            totalCost -= cost;
        }
    }


    private Vector3 GetRandomPositionForEnemy() => _enemiesZone.bounds.GetRandomPoint();
}