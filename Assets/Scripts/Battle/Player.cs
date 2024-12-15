using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoSingleton<Player>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerStateMachine _stateMachine;
    // public List<Enemy> _enemies => GameManager.Instance.CurrentStage.Enemies;
    private List<Enemy> _enemies;
    // private List<Enemy> _enemies;

    public event Action OnAttackStarted;
    public event Action<Enemy, Action<Healthable>> OnAttackPerformed;
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    public event Action OnStageStartTriggered;
    private float _attackCooldown = 3f;
    private float _timeToAttack;
    // private Enemy _currentTarget;
    private float _rotationSpeed = 10f;
    private float _damage = 5;
    private float _speed = 4;
    // private bool _isMoving;
    // private Transform _moveTarget;
    public Healthable Healthable { get; private set; }

    private void Awake()
    {
        _stateMachine = new PlayerStateMachine(this);
        _stateMachine.Initialize(_stateMachine.PlayerIdleState);
    }

    private void Start()
    {
        Healthable = GetComponent<Healthable>();
    }

    void Update()
    {
        Debug.Log(_stateMachine.CurrentState);
        _stateMachine.CurrentState.Update();
    }

    private void OnEnable()
    {
        // Enemy.OnAnyEnemyDied += Enemy_OnDied;
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
    }

    private void GameManager_OnStageChanged()
    {
        _stateMachine.ChangeState(new PlayerMoveState(this, GameManager.Instance.CurrentStage.PointForPlayer));
    }

    private void GameManager_OnStageStarted()
    {
        switch (GameManager.Instance.CurrentStage)
        {
            case BattleStage battleStage:
                _enemies = battleStage.Enemies;
                // _stateMachine.ChangeState(new PlayerMoveState(this, GetNearestEnemy(_enemies).transform));
                _stateMachine.ChangeState(new PlayerAttackState(this, GetNearestEnemy(_enemies)));
                break;
            case TreasureStage treasureStage:
                _stateMachine.ChangeState(new PlayerMoveState(this, treasureStage.Chest.transform));
                break;
        }

        Debug.Log(GameManager.Instance.CurrentStage);
    }

    // private void Enemy_OnDied(Enemy enemy)
    // {
    //     if (_currentTarget == enemy) ChangeEnemy();
    // }

    // public void TryChangeEnemy()
    // {
    //     if (_currentTarget == null)
    //     {
    //         ChangeEnemy();
    //     }
    // }

    // private void ChangeEnemy()
    // {
    //     _currentTarget = _enemies is not null && _enemies.Count > 0 ? GetNearestEnemy(_enemies) : null;
    // }

    public void TryAttack(Enemy enemy)
    {
        if (_timeToAttack > 0)
        {
            _timeToAttack -= Time.deltaTime;
            return;
        }

        Attack(enemy);
    }

    private void Attack(Enemy enemy)
    {
        OnAttackStarted?.Invoke();
        StartCoroutine(PerformAttack(enemy));
        _timeToAttack = _attackCooldown;
    }

    private IEnumerator PerformAttack(Enemy enemy)
    {
        yield return new WaitForSeconds(2);
        OnAttackPerformed?.Invoke(enemy, DealDamage);
    }

    public void RotateToTarget(Vector3 targetPosition)
    {
        var moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
    }

    private void DealDamage(Healthable healthable)
    {
        healthable.TakeDamage(_damage);
    }

    private Enemy GetNearestEnemy(List<Enemy> enemies)
    {
        var enemy = enemies.OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position)).First();
        // Enemies.Remove(enemy);
        return enemy;
    }

    // public void MoveToTarget()
    // {
    //     var moveDirection = (_moveTarget.position - transform.position).normalized;
    //     if (Vector3.Distance(transform.position, _moveTarget.position) > 0.1f)
    //     {
    //         RotateToTarget(_moveTarget.position);
    //         transform.position += moveDirection * (_speed * Time.deltaTime);
    //         // OnStartMoving?.Invoke(this, EventArgs.Empty);
    //     }
    //     else
    //     {
    //         OnEndMoving?.Invoke();
    //         _stateMachine.ChangeState(_stateMachine.PlayerAttackState);
    //         _isMoving = false;
    //     }
    // }
    public void MoveToTarget(Transform target)
    {
        var moveDirection = (target.position - transform.position).normalized;
        if (Vector3.Distance(transform.position, target.position) > 0.1f)
        {
            RotateToTarget(target.position);
            transform.position += moveDirection * (_speed * Time.deltaTime);
        }
        else
        {
            ChangeBehaviorAfterMove(target);
        }
    }

    // public void SetMoveTarget(Transform point)
    // {
    //     _moveTarget = point;
    //     OnStartMoving?.Invoke();
    // }
    public void StartMove()
    {
        OnStartMoving?.Invoke();
    }

    public void EndMove()
    {
        OnEndMoving?.Invoke();
    }

    private void ChangeBehaviorAfterMove(Transform target)
    {
        if (target.TryGetComponent(out Enemy enemy))
        {
            _stateMachine.ChangeState(new PlayerAttackState(this, enemy));
        }
        else if (target.TryGetComponent(out Chest chest))
        {
            _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
            LevelGrid.Instance.TemporaryGridSystem.SpawnGridItem(ItemSpawner.Instance.SpawnItem(chest.GetItem()));
        }
        else if (target.TryGetComponent(out StageStartTrigger stageStartTrigger))
        {
            _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
            OnStageStartTriggered?.Invoke();
        }
        else
        {
            _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
        }
    }

    public void ChangeBehaviorAfterKill()
    {
        if (_enemies.Count > 0) _stateMachine.ChangeState(new PlayerAttackState(this, GetNearestEnemy(_enemies)));
        else _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
    }
}