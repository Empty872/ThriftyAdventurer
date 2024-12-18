using System;
using UnityEngine;

[RequireComponent(typeof(Healthable))]
[RequireComponent(typeof(Attackable))]
[RequireComponent(typeof(Characteristics))]
public abstract class Unit : MonoBehaviour
{
    protected UnitStateMachine _stateMachine;
    public Characteristics Characteristics { get; private set; }
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    private float _rotationSpeed = 10f;
    public Healthable Healthable { get; private set; }
    protected Attackable _attackable;

    private void Awake()
    {
        OnAwake();
    }

    private void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    public void TryAttack(Unit target)
    {
        if (Vector3.Distance(transform.position, target.transform.position) > Characteristics.AttackRange)
        {
            _stateMachine.ChangeState(new UnitMoveState(this, target.transform, MovementMode.Attack));
            return;
        }

        _attackable.TryAttack(target.GetComponent<Healthable>());
    }

    public void RotateToTarget(Vector3 targetPosition)
    {
        var moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
    }

    public void MoveToTarget(Transform target, MovementMode mode)
    {
        var moveDirection = (target.position - transform.position).normalized;
        var stopDistance = GetStopDistance(mode);
        Debug.Log($"{Vector3.Distance(transform.position, target.position)} {stopDistance}");
        if (Vector3.Distance(transform.position, target.position) > stopDistance)
        {
            RotateToTarget(target.position);
            transform.position += moveDirection * (Characteristics.Speed * Time.deltaTime);
        }
        else
        {
            ChangeBehaviorAfterMove(target, mode);
        }
    }

    protected virtual float GetStopDistance(MovementMode mode)
    {
        return mode switch
        {
            MovementMode.Attack => Characteristics.AttackRange,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
        };
    }

    public void StartMove()
    {
        OnStartMoving?.Invoke();
    }

    public void EndMove()
    {
        OnEndMoving?.Invoke();
    }

    protected virtual void ChangeBehaviorAfterMove(Transform target, MovementMode mode)
    {
        switch (mode)
        {
            case MovementMode.Attack:
                if (target.TryGetComponent(out Unit unit))
                {
                    _stateMachine.ChangeState(new UnitAttackState(this, unit));
                }
                else
                {
                    throw new Exception("This is no unit");
                }
                break;
            default:
                throw new Exception("Cannot use such mode");
        }
    }

    protected void OnAwake()
    {
        _stateMachine = new UnitStateMachine(this);
        _stateMachine.Initialize(_stateMachine.UnitIdleState);
        Healthable = GetComponent<Healthable>();
        _attackable = GetComponent<Attackable>();
        Characteristics = GetComponent<Characteristics>();
    }

    public abstract void ChangeBehaviorAfterKill();
}