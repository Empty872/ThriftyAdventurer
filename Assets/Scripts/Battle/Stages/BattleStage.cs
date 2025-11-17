using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;

public class BattleStage : Stage
{
    protected List<Enemy> _enemies = new();
    [SerializeField] protected Collider _enemiesZone;
    public List<Enemy> Enemies => _enemies;

    protected void Enemy_OnDied(Enemy enemy)
    {
        enemy.OnDied -= Enemy_OnDied;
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

    public override void Initialize(BiomeType biomeType)
    {
        base.Initialize(biomeType);
        Initialize(GameController.Instance.CurrentStageIndex);
    }

    public virtual void Initialize(int totalCost)
    {
        var enemiesCosts = DataHolder.Instance.GetEnemiesCosts(_biomeType);
        while (totalCost > 0)
        {
            var cost = enemiesCosts.Where(cost => cost <= totalCost).ToList().GetRandomElement();
            var enemy = EnemyFactory.Instance.Create(GetRandomPositionForEnemy(), _biomeType, cost);
            enemy.transform.forward = Vector3.back;
            _enemies.Add(enemy);
            enemy.OnDied += Enemy_OnDied;
            totalCost -= cost;
        }
    }


    protected Vector3 GetRandomPositionForEnemy() => _enemiesZone.bounds.GetRandomPoint();
}