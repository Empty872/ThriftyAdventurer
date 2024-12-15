using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleStage : Stage
{
    [SerializeField] private List<Enemy> _enemies;
    public List<Enemy> Enemies => _enemies;

    private void OnEnable()
    {
        foreach (var enemy in _enemies)
        {
            enemy.OnDied += Enemy_OnDied;
        }
    }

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
}