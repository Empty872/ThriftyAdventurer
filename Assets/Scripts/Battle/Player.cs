using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
[RequireComponent(typeof(Healthable))]
[RequireComponent(typeof(Attackable))]
public class Player : MonoSingleton<Player>
{
    private PlayerStateMachine _stateMachine;
    private List<Enemy> _enemies;
    public Characteristics Characteristics { get; private set; }
    private float _interactionRange = 1.5f;
    private float _closeRange = 0.1f;
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    public event Action OnStageStartTriggered;
    private float _rotationSpeed = 10f;
    public Healthable Healthable;
    private Attackable _attackable;

    private void Awake()
    {
        _stateMachine = new PlayerStateMachine(this);
        _stateMachine.Initialize(_stateMachine.PlayerIdleState);
        Healthable = GetComponent<Healthable>();
        _attackable = GetComponent<Attackable>();
        Characteristics = GetComponent<Characteristics>();
    }

    private void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    private void OnEnable()
    {
        // Enemy.OnAnyEnemyDied += Enemy_OnDied;
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
        LevelGrid.Instance.MainWeaponGridCell.OnItemUpdated += MainWeaponGridCell_OnItemUpdated;
    }

    private void MainWeaponGridCell_OnItemUpdated()
    {
        var item = LevelGrid.Instance.MainWeaponGridCell.Item;
        if (item is null) _attackable.ChangeWeaponType(WeaponType.Null);
        else _attackable.ChangeWeaponType(LevelGrid.Instance.MainWeaponGridCell.Item.ItemData.WeaponType);
    }

    private void GameManager_OnStageChanged()
    {
        _stateMachine.ChangeState(new PlayerMoveState(this, GameManager.Instance.CurrentStage.PointForPlayer,
            MovementMode.Close));
    }

    private void GameManager_OnStageStarted()
    {
        switch (GameManager.Instance.CurrentStage)
        {
            case BattleStage battleStage:
                _enemies = battleStage.Enemies;
                _stateMachine.ChangeState(new PlayerAttackState(this, GetNearestEnemy(_enemies)));
                break;
            case TreasureStage treasureStage:
                _stateMachine.ChangeState(new PlayerMoveState(this, treasureStage.Chest.transform,
                    MovementMode.Interact));
                break;
        }
    }

    public void TryAttack(Enemy enemy)
    {
        if (Vector3.Distance(transform.position, enemy.transform.position) > Characteristics.AttackRange)
        {
            _stateMachine.ChangeState(new PlayerMoveState(this, enemy.transform, MovementMode.Attack));
            return;
        }

        _attackable.TryAttack(enemy);
    }

    // private void StartAttack(Enemy enemy)
    // {
    //     OnAttackStarted?.Invoke();
    //     StartCoroutine(PerformAttack(enemy));
    //     _timeToAttack = Characteristics.AttackCooldown;
    // }

    // private IEnumerator PerformAttack(Enemy enemy)
    // {
    //     yield return new WaitForSeconds(2);
    //     OnAttackPerformed?.Invoke(enemy, DealDamage);
    // }

    public void RotateToTarget(Vector3 targetPosition)
    {
        var moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
    }

    // private void DealDamage(Healthable healthable)
    // {
    //     healthable.TakeDamage(Characteristics.Attack);
    // }

    private Enemy GetNearestEnemy(List<Enemy> enemies)
    {
        var enemy = enemies.OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position)).First();
        // Enemies.Remove(enemy);
        return enemy;
    }

    public void MoveToTarget(Transform target, MovementMode mode)
    {
        var moveDirection = (target.position - transform.position).normalized;
        var stopDistance = mode switch
        {
            MovementMode.Attack => Characteristics.AttackRange,
            MovementMode.Interact => _interactionRange,
            MovementMode.Close => _closeRange,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
        };
        // Debug.Log($"{Vector3.Distance(transform.position, target.position)} {stopDistance}");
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

    public void StartMove()
    {
        OnStartMoving?.Invoke();
    }

    public void EndMove()
    {
        OnEndMoving?.Invoke();
    }

    private void ChangeBehaviorAfterMove(Transform target, MovementMode mode)
    {
        switch (mode)
        {
            case MovementMode.Attack:
                if (target.TryGetComponent(out Enemy enemy))
                {
                    _stateMachine.ChangeState(new PlayerAttackState(this, enemy));
                }
                else
                {
                    throw new Exception("This is no enemy");
                }

                break;
            case MovementMode.Interact:
                if (target.TryGetComponent(out Chest chest))
                {
                    _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
                    LevelGrid.Instance.TemporaryGridSystem.SpawnGridItem(
                        ItemSpawner.Instance.SpawnItem(chest.GetItem()));
                }
                else
                {
                    throw new Exception("This is no chest");
                }

                break;
            case MovementMode.Close:
                if (target.TryGetComponent(out StageStartTrigger stageStartTrigger))
                {
                    _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
                    OnStageStartTriggered?.Invoke();
                }
                else
                {
                    throw new Exception("This is no anything");
                }

                break;
            default:
                _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
                break;
        }
    }

    public void ChangeBehaviorAfterKill()
    {
        if (_enemies.Count > 0) _stateMachine.ChangeState(new PlayerAttackState(this, GetNearestEnemy(_enemies)));
        else _stateMachine.ChangeState(_stateMachine.PlayerIdleState);
    }
}