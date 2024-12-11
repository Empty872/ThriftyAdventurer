using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleStage : MonoBehaviour
{
    [SerializeField] private Transform _pointForPlayer;
    [SerializeField] private List<Enemy> _enemies;
    public Transform PointForPlayer => _pointForPlayer;
    public List<Enemy> Enemies => _enemies;
    public event Action OnStageCompleted;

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

    private void CompleteStage()
    {
        OnStageCompleted?.Invoke();
    }

    public void StartStage()
    {
        foreach (var enemy in Enemies)
        {
            enemy.Activate();
        }
    }
}