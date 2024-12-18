using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ArrowProjectile : MonoBehaviour
{
    private Vector3 _targetPosition;
    private Enemy _enemy;
    [SerializeField] private Transform _hitPoint;
    [SerializeField] private Transform _trail;
    [SerializeField] private Transform _hitVfxPrefab;

    private Action<Healthable> _onHitAffectAction;

    // private float _speed = 25f;
    private float _reachedTargetDistance = 0.2f;
    private float _speed = 25f;
    private float _targetPositionY = 1.3f;

    public void Setup(Enemy enemy,
        Action<Healthable> onHitAffectAction)
    {
        _enemy = enemy;
        _targetPosition = enemy.transform.position + Vector3.up * _targetPositionY;
        transform.LookAt(_targetPosition);
        _onHitAffectAction = onHitAffectAction;
    }

    protected void Move()
    {
        var moveDir = (_enemy.transform.position - _hitPoint.position).normalized;
        transform.position += moveDir * (_speed * Time.deltaTime);
        if (Vector3.Distance(_enemy.transform.position, _hitPoint.position) < _reachedTargetDistance)
        {
            if (_trail != null)
            {
                _trail.parent = null;
            }

            Instantiate(_hitVfxPrefab, _targetPosition, Quaternion.identity);
            _onHitAffectAction.Invoke(_enemy.Healthable);
            Destroy(gameObject);
        }
    }

    protected void SetHitPoint(Transform hitPoint)
    {
        _hitPoint = hitPoint;
    }

    private void Update()
    {
        Move();
    }
}