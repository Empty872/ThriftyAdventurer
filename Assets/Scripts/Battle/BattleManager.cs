using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoSingleton<BattleManager>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private List<Transform> _points;
    [SerializeField] private List<Enemy> _enemies;
    private int _currentPointIndex;
    public List<Enemy> Enemies => _enemies;
    // public event Action<Enemy> OnEnemyDied;
    // public event Action OnAllEnemiesEnded;

    private void OnEnable()
    {
        foreach (var enemy in _enemies)
        {
            enemy.OnDied += Enemy_OnDied;
        }
    }

    private void Enemy_OnDied(Enemy enemy)
    {
        // Debug.Log(enemy);
        // Debug.Log(_enemies.Count);
        _enemies.Remove(enemy);
        // OnEnemyDied?.Invoke(enemy);
        // Debug.Log(_enemies.Count);
        if (_enemies.Count == 0) EndWave();
    }

    private void MoveToNextPoint()
    {
        var point = _points[_currentPointIndex++];
        Debug.Log(point);
        Player.Instance.SetMoveTarget(point);
    }

    private void EndWave()
    {
        MoveToNextPoint();
    }

    void Start()
    {
        MoveToNextPoint();
    }

    // Update is called once per frame
    void Update()
    {
    }
}