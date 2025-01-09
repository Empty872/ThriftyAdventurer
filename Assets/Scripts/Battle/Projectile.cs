using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 _targetPosition;
    private Healthable _healthable;
    [SerializeField] private Transform _hitPoint;
    [SerializeField] private Transform _trail;
    [SerializeField] private Transform _hitVfxPrefab;

    private Action<Healthable> _onHitAffectAction;

    // private float _speed = 25f;
    private float _reachedTargetDistance = 0.2f;
    [SerializeField] private float _speed = 25f;
    private float _targetPositionY = 1.3f;

    public void Setup(Healthable healthable,
        Action<Healthable> onHitAffectAction)
    {
        _healthable = healthable;
        _targetPosition = healthable.transform.position + Vector3.up * _targetPositionY;
        transform.LookAt(_targetPosition);
        _onHitAffectAction = onHitAffectAction;
    }

    protected void Move()
    {
        var targetPosition = _healthable.transform.position + Vector3.up * _targetPositionY;
        var moveDir = (targetPosition - _hitPoint.position).normalized;
        transform.position += moveDir * (_speed * Time.deltaTime);
        if (Vector3.Distance(targetPosition, _hitPoint.position) < _reachedTargetDistance)
        {
            if (_trail != null)
            {
                _trail.parent = null;
            }

            Instantiate(_hitVfxPrefab, _targetPosition, Quaternion.identity);
            _onHitAffectAction.Invoke(_healthable);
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