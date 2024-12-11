using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoSingleton<Player>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerStateMachine _stateMachine;
    public List<Enemy> Enemies => GameManager.Instance.CurrentStage.Enemies;

    public event Action OnAttackStarted;
    public event Action<Enemy, Action<Healthable>> OnAttackPerformed;
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    private float _attackCooldown = 3f;
    private float _timeToAttack;
    private Enemy _currentTarget;
    private float _rotationSpeed = 10f;
    private float _damage = 5;
    private float _speed = 4;
    private bool _isMoving;
    private Transform _moveTarget;
    public Healthable Healthable { get; private set; }

    private void Awake()
    {
        _stateMachine = new PlayerStateMachine(this);
        _stateMachine.Initialize(_stateMachine.PlayerChangeStageState);
    }

    private void Start()
    {
        Healthable = GetComponent<Healthable>();
    }

    void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    private void OnEnable()
    {
        Debug.Log("OnEnable");
        Enemy.OnAnyEnemyDied += Enemy_OnDied;
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
    }

    private void GameManager_OnStageChanged()
    {
        Debug.Log(GameManager.Instance.CurrentStage.PointForPlayer);
        SetMoveTarget(GameManager.Instance.CurrentStage.PointForPlayer);
        _stateMachine.ChangeState(_stateMachine.PlayerChangeStageState);
    }

    private void Enemy_OnDied(Enemy enemy)
    {
        if (_currentTarget == enemy) ChangeEnemy();
    }

    public void TryChangeEnemy()
    {
        Debug.Log("Tried");
        if (_currentTarget == null)
        {
            ChangeEnemy();
        }
    }

    private void ChangeEnemy()
    {
        _currentTarget = Enemies is not null && Enemies.Count > 0 ? GetNearestEnemy() : null;
    }

    public void TryAttack()
    {
        if (_timeToAttack > 0)
        {
            _timeToAttack -= Time.deltaTime;
            return;
        }

        if (_currentTarget != null) Attack();
    }

    private void Attack()
    {
        OnAttackStarted?.Invoke();
        StartCoroutine(PerformAttack());
        _timeToAttack = _attackCooldown;
    }

    private IEnumerator PerformAttack()
    {
        yield return new WaitForSeconds(2);
        OnAttackPerformed?.Invoke(_currentTarget, DealDamage);
    }

    private void RotateToTarget(Vector3 targetPosition)
    {
        // if (_currentTarget == null) return;
        // var targetPosition = _currentTarget.transform.position;
        var moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
    }

    public void RotateToCurrentEnemy()
    {
        if (_currentTarget is null) return;
        RotateToTarget(_currentTarget.transform.position);
    }

    private void DealDamage(Healthable healthable)
    {
        healthable.TakeDamage(_damage);
    }

    private Enemy GetNearestEnemy()
    {
        var enemy = Enemies.OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position)).First();
        // Enemies.Remove(enemy);
        return enemy;
    }

    public void MoveToTarget()
    {
        var moveDirection = (_moveTarget.position - transform.position).normalized;
        if (Vector3.Distance(transform.position, _moveTarget.position) > 0.1f)
        {
            RotateToTarget(_moveTarget.position);
            transform.position += moveDirection * (_speed * Time.deltaTime);
            // OnStartMoving?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            OnEndMoving?.Invoke();
            _stateMachine.ChangeState(_stateMachine.PlayerBattleState);
            _isMoving = false;
        }
        // Debug.Log($"{transform.position} {point.position}");
        // transform.position += transform.forward * (_speed * Time.deltaTime);

        // transform.DOMoveZ(-7, 3);
    }

    public void SetMoveTarget(Transform point)
    {
        _moveTarget = point;
        OnStartMoving?.Invoke();
        _isMoving = true;
    }
}