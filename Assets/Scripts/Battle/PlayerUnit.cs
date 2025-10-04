using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;

public class PlayerUnit : Unit
{
    private List<Enemy> _enemies;
    private float _interactionRange = 1.5f;
    private float _closeRange = 0.1f;
    private Equipment _equipment;
    public Equipment Equipment => _equipment;
    public event Action OnStageStartTriggered;

    protected override void Awake()
    {
        base.Awake();
        Init();
    }

    public void Init()
    {
        _equipment = new Equipment();
    }


    private void OnEnable()
    {
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
        foreach (var equipmentSlot in _equipment.EquipmentSlots)
        {
            equipmentSlot.OnItemChanged+= EquipmentSlot_OnItemChanged;
        }
    }

    private void EquipmentSlot_OnItemChanged(EquipmentSlot equipmentSlot, Item oldItem, Item newItem)
    {
        if (equipmentSlot.EquipmentType is not EquipmentType.MainWeapon)
        {
            return;
        }

        if (newItem is null)
        {
            _attackable.ChangeWeaponType(WeaponType.Fist);
        }
        else
        {
            _attackable.ChangeWeaponType(newItem.ItemData.WeaponType);
        }
    }

    private void GameManager_OnStageChanged()
    {
        _stateMachine.ChangeState(new UnitMoveState(this, GameManager.Instance.CurrentStage.PointForPlayer,
            MovementMode.Close));
    }

    private void GameManager_OnStageStarted()
    {
        switch (GameManager.Instance.CurrentStage)
        {
            case BattleStage battleStage:
                _enemies = battleStage.Enemies;
                _stateMachine.ChangeState(new UnitAttackState(this, GetNearestEnemy(_enemies)));
                break;
            case TreasureStage treasureStage:
                _stateMachine.ChangeState(new UnitMoveState(this, treasureStage.Chest.transform,
                    MovementMode.Interact));
                break;
        }
    }

    private Enemy GetNearestEnemy(List<Enemy> enemies)
    {
        var enemy = enemies.OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position)).First();
        return enemy;
    }

    protected override float GetStopDistance(MovementMode mode)
    {
        return mode switch
        {
            MovementMode.Attack => Characteristics.AttackRange,
            MovementMode.Interact => _interactionRange,
            MovementMode.Close => _closeRange,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
        };
    }

    protected override void ChangeBehaviorAfterMove(Transform target, MovementMode mode)
    {
        switch (mode)
        {
            case MovementMode.Attack:
                if (target.TryGetComponent(out Enemy enemy))
                {
                    _stateMachine.ChangeState(new UnitAttackState(this, enemy));
                }
                else
                {
                    throw new Exception("This is no enemy");
                }

                break;
            case MovementMode.Interact:
                if (target.TryGetComponent(out Chest chest))
                {
                    _stateMachine.ChangeState(_stateMachine.UnitIdleState);
                    var items = chest.GetItems();
                    LevelGrid.Instance.TemporaryGridSystem.SpawnGridItems(items);
                }
                else
                {
                    throw new Exception("This is no chest");
                }

                break;
            case MovementMode.Close:
                if (target.TryGetComponent(out StageStartTrigger stageStartTrigger))
                {
                    _stateMachine.ChangeState(_stateMachine.UnitIdleState);
                    OnStageStartTriggered?.Invoke();
                }
                else
                {
                    throw new Exception("This is no anything");
                }

                break;
            default:
                _stateMachine.ChangeState(_stateMachine.UnitIdleState);
                break;
        }
    }

    public override void ChangeBehaviorAfterKill()
    {
        if (_enemies.Count > 0) _stateMachine.ChangeState(new UnitAttackState(this, GetNearestEnemy(_enemies)));
        else _stateMachine.ChangeState(_stateMachine.UnitIdleState);
    }
}