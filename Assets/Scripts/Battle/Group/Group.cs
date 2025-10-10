using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle;
using UnityEngine;

public class Group : MonoBehaviour
{
    [SerializeField] private Transform _groupPoint;
    [SerializeField] private List<PlayerUnit> _playerUnits;
    [SerializeField] private PlayerUnit _mainPlayerUnit;
    [SerializeField] private List<GroupSlot> _groupSlots;
    [SerializeField] private SerializedDictionary<PlayerUnit, GroupSlot> _unitsToGroupSlots;
    private float _interactionRange = 1.5f;
    private float _closeRange = 0.1f;
    private GroupStateMachine _stateMachine;
    public Transform GroupPoint => _groupPoint;
    public List<PlayerUnit> PlayerUnits => _playerUnits;
    public SerializedDictionary<PlayerUnit, GroupSlot> UnitsToGroupSlots => _unitsToGroupSlots;
    public event Action OnStageStartTriggered;

    private void Awake()
    {
        _stateMachine = new GroupStateMachine(this);
    }

    private void OnEnable()
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageStarted += GameManager_OnStageStarted;
    }

    private void OnDisable()
    {
        GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        GameController.Instance.OnStageStarted -= GameManager_OnStageStarted;
    }

    private void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    private void GameManager_OnStageChanged()
    {
        _stateMachine.Initialize(new MovingGroupState(_stateMachine,
            GameController.Instance.CurrentStage.PointForPlayer, OnStageStartTriggered));
    }

    private void GameManager_OnStageStarted()
    {
        switch (GameController.Instance.CurrentStage)
        {
            case BattleStage battleStage:
                _stateMachine.ChangeState(new FightingGroupState(_stateMachine, battleStage));
                break;
            case TreasureStage treasureStage:
                _stateMachine.ChangeState(new SingleUnitMovingGroupState(_stateMachine, _mainPlayerUnit,
                    treasureStage.UnitLootPoint, treasureStage.Loot));
                break;
        }
    }

    public bool CanAddNewUnit() => _groupSlots.Any(slot => slot.PlayerUnit is null);

    public void AddUnit(PlayerUnit unit)
    {
        var emptySlot = _groupSlots.FirstOrDefault(slot => slot.PlayerUnit is null);
        if (emptySlot is null)
        {
            throw new NullReferenceException("There is no empty slot");
        }

        _playerUnits.Add(unit);
        emptySlot.PlayerUnit = unit;
        unit.transform.SetParent(transform);
    }
}