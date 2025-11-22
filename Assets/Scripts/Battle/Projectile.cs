using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Transform _hitPoint;
    [SerializeField] private Transform _trailHolder;
    [SerializeField] private TrailRenderer _trail;
    [SerializeField] private ParticleSystem _hitVfx;
    [SerializeField] private ProjectileType _projectileType;
    [SerializeField] private float _speed = 25f;
    private Vector3 _targetPosition;
    private Healthable _healthable;
    private Transform _trailTransform;
    private AttackType _attackType = AttackType.Specific;
    private Vector3 _startPosition;
    private UnitType _targetUnitType;
    public bool readyToBeReleased;

    public ProjectileType ProjectileType => _projectileType;

    private Action<Healthable> _onHitAffectAction;

    private const float REACHED_TARGET_DISTANCE = 0.45f;
    private const float TARGET_POSITION_Y = 1.3f;
    private const float TIME_TO_RELEASE = 1.3f;
    public BaseItemData ItemData { get; private set; }

    private void Awake()
    {
        if (_trail != null)
        {
            _trailTransform = _trail.transform;
        }
    }

    public void Setup(Healthable healthable,
        Action<Healthable> onHitAffectAction)
    {
        _attackType = AttackType.Specific;
        _healthable = healthable;
        _targetPosition = healthable.transform.position + Vector3.up * TARGET_POSITION_Y;
        transform.LookAt(_targetPosition);
        _onHitAffectAction = onHitAffectAction;
        _targetUnitType = healthable.Unit.GetUnitType();
    }

    protected void Move()
    {
        if (_attackType is AttackType.Straight)
        {
            MoveStraight();
            return;
        }

        if (_healthable == null)
        {
            _attackType = AttackType.Straight;
            MoveStraight();
            return;
        }

        MoveToSpecificTarget();
    }

    protected void SetHitPoint(Transform hitPoint)
    {
        _hitPoint = hitPoint;
    }

    public void SetTransform(Transform startTransform)
    {
        transform.position = startTransform.position;
        transform.rotation = startTransform.rotation;
        _startPosition = startTransform.position;
    }

    private void Update()
    {
        Move();
    }

    public void ResetVfx()
    {
        if (_trail != null)
        {
            _trail.Clear();
            _trailTransform.parent = _trailHolder;
            _trailTransform.position = _trailHolder.position;
        }

        if (_hitVfx != null)
        {
            _hitVfx.Clear();
            _hitVfx.transform.parent = transform;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_attackType is not AttackType.Straight)
        {
            return;
        }

        if (other.TryGetComponent(out Healthable healthable))
        {
            if (healthable.Unit.GetUnitType() == _targetUnitType)
            {
                Hit(healthable);
            }
        }
    }

    private void MoveToSpecificTarget()
    {
        var targetPosition = _healthable.transform.position + Vector3.up * TARGET_POSITION_Y;
        var moveDir = (targetPosition - _hitPoint.position).normalized;
        transform.position += moveDir * (_speed * Time.deltaTime);
        if (Vector3.Distance(targetPosition, _hitPoint.position) < REACHED_TARGET_DISTANCE)
        {
            Hit(_healthable);
        }
    }

    private void MoveStraight()
    {
        transform.position += transform.forward * (_speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, _startPosition) > 100)
        {
            GeneralObjectPool.Instance.ReleaseProjectileDelayedInvoke(this, TIME_TO_RELEASE);
        }
    }

    private void Hit(Healthable healthable)
    {
        if (_trail != null)
        {
            _trailTransform.parent = GeneralObjectPool.Instance.transform;
        }

        _hitVfx.transform.parent = GeneralObjectPool.Instance.transform;
        // _hitVfx.transform.position = healthable.transform.position;
        _hitVfx.Play();
        _onHitAffectAction.Invoke(healthable);
        GeneralObjectPool.Instance.ReleaseProjectileDelayedInvoke(this, TIME_TO_RELEASE);
    }

    public void SetItemData(BaseItemData itemData)
    {
        ItemData = itemData;
    }
}

public enum ProjectileType
{
    Arrow,
    Fireball,
    Stone,
}

public enum AttackType
{
    Specific,
    Straight
}