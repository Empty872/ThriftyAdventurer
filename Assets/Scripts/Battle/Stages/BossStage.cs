using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;

public class BossStage : BattleStage
{
    [SerializeField] private Transform _bossPoint1;
    [SerializeField] private Transform _bossPoint2;
    [SerializeField] private Transform _bossPoint3;

    public override StageType GetStageType() => StageType.Boss;


    public override void Initialize(int totalCost)
    {
        var enemiesCosts = DataHolder.Instance.GetEnemiesCosts(_biomeType);
        var bosses = new List<Enemy>();
        var bossesCosts = DataHolder.Instance.GetBossesCosts(_biomeType);
        while (totalCost > 0 && bossesCosts.Min() <= totalCost)
        {
            var cost = bossesCosts.Where(cost => cost <= totalCost).ToList().GetRandomElement();
            var enemy = EnemyFactory.Instance.CreateBoss(GetRandomPositionForEnemy(), _biomeType, cost);
            enemy.transform.forward = Vector3.back;
            _enemies.Add(enemy);
            enemy.OnDied += Enemy_OnDied;
            totalCost -= cost;
            bosses.Add(enemy);
        }

        if (bosses.Count == 1)
        {
            bosses[0].transform.position = _bossPoint1.position;
        }

        if (bosses.Count == 2)
        {
            bosses[0].transform.position = _bossPoint2.position;
            bosses[1].transform.position = _bossPoint3.position;
        }

        if (bosses.Count >= 3)
        {
            bosses[0].transform.position = _bossPoint1.position;
            bosses[1].transform.position = _bossPoint2.position;
            bosses[2].transform.position = _bossPoint3.position;
        }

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
}