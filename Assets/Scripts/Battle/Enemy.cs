using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Healthable Healthable { get; private set; }
    public Characteristics Characteristics { get; private set; }

    public event Action OnAttackStarted;
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    // public event Action<float, float> OnHealthChanged;
    public event Action<Enemy> OnDied;
    public static event Action<Enemy> OnAnyEnemyDied;
    // private float _damage = 1f;
    // private float _speed = 1f;
    private float _rotationSpeed = 10f;
    // private float _attackCooldown = 3f;
    private float _timeToAttack;
    private float _attackPerformDelay = 0.85f;
    // private bool _isActive;
    public EnemyStateMachine StateMachine { get; private set; }
    private float _distanceToAttack = 1.5f;

    private void OnEnable()
    {
        Healthable.OnDied += Healthable_OnDied;
    }

    private void Healthable_OnDied()
    {
        OnDied?.Invoke(this);
        OnAnyEnemyDied?.Invoke(this);
    }

    void Awake()
    {
        Healthable = GetComponent<Healthable>();
        Characteristics = GetComponent<Characteristics>();
        StateMachine = new EnemyStateMachine(this);
        StateMachine.Initialize(StateMachine.EnemyIdleState);
    }

    public void TryAttack()
    {
        if (_timeToAttack > 0)
        {
            _timeToAttack -= Time.deltaTime;
            return;
        }

        Attack();
    }

    private void Attack()
    {
        OnAttackStarted?.Invoke();
        StartCoroutine(DealDelayedDamage(Player.Instance.Healthable));
        _timeToAttack = Characteristics.AttackCooldown;
    }

    private IEnumerator DealDelayedDamage(Healthable healthable)
    {
        yield return new WaitForSeconds(_attackPerformDelay);
        healthable.TakeDamage(Characteristics.Attack);
    }

    // Update is called once per frame
    void Update()
    {
        // if (!_isActive) return;
        StateMachine.CurrentState.Update();
        // Move();
    }

    // private void Move()
    // {
    //     transform.position += transform.forward * (_speed * Time.deltaTime);
    //     OnStartMoving?.Invoke();
    // }
    public void EndMove()
    {
        OnEndMoving?.Invoke();
    }

    public void StartMove()
    {
        OnStartMoving?.Invoke();
    }

    public void MoveToTarget(Transform target)
    {
        if (!CanReachTarget(target))
        {
            var moveDirection = (target.position - transform.position).normalized;
            transform.forward =
                Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
            transform.position += moveDirection * (Characteristics.Speed * Time.deltaTime);
        }
        else
        {
            StateMachine.ChangeState(StateMachine.EnemyAttackState);
        }
    }

    private bool CanReachTarget(Transform target)
    {
        return Vector3.Distance(transform.position, target.position) <= _distanceToAttack;
    }


    public void Activate()
    {
        if (CanReachTarget(Player.Instance.transform)) StateMachine.ChangeState(StateMachine.EnemyAttackState);
        else StateMachine.ChangeState(StateMachine.EnemyMoveState);
        // _isActive = true;
    }
}