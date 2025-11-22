using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using Saves;
using UnityEngine;

public class Group : MonoBehaviour
{
    [SerializeField] private Transform _groupPoint;
    [SerializeField] private List<PlayerUnit> _startPlayerUnits;
    private List<PlayerUnit> _playerUnits = new();
    [SerializeField] private List<GroupSlot> _groupSlots;
    private Dictionary<PlayerUnit, GroupSlot> _unitsToGroupSlots = new();
    [SerializeField] private List<Sprite> _icons;

    // private float _interactionRange = 1.5f;
    // private float _closeRange = 0.1f;
    private GroupStateMachine _stateMachine;
    public Transform GroupPoint => _groupPoint;
    public List<PlayerUnit> PlayerUnits => _playerUnits;
    public List<GroupSlot> GroupSlots => _groupSlots;
    public Dictionary<PlayerUnit, GroupSlot> UnitsToGroupSlots => _unitsToGroupSlots;
    public event Action OnStageStartTriggered;
    public event Action OnAllUnitsDied;


    private void Awake()
    {
        _stateMachine = new GroupStateMachine(this);
        foreach (var unit in _startPlayerUnits)
        {
            AddUnit(unit);
        }

        _stateMachine.Initialize(_stateMachine.IdleGroupState);
    }

    private void OnEnable()
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageStarted += GameManager_OnStageStarted;
        Healthable.OnAnyDied += OnAnyUnitDied;
    }


    private void OnDisable()
    {
        GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        GameController.Instance.OnStageStarted -= GameManager_OnStageStarted;
        Healthable.OnAnyDied -= OnAnyUnitDied;
    }

    private void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    private void GameManager_OnStageChanged()
    {
        _stateMachine.ChangeState(new MovingGroupState(_stateMachine,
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
                _stateMachine.ChangeState(new SingleUnitMovingGroupState(_stateMachine,
                    _playerUnits.OrderBy(unit =>
                        Vector3.Distance(unit.transform.position, treasureStage.UnitLootPoint.position)).First(),
                    treasureStage.UnitLootPoint, treasureStage.Loot));
                break;
        }
    }

    private void OnAnyUnitDied(Unit unit)
    {
        if (unit is PlayerUnit playerUnit)
        {
            RemoveUnit(playerUnit);
        }

        if (_playerUnits.Count == 0)
        {
            OnAllUnitsDied?.Invoke();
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

        unit.SetIcon(GetIcon());
        _playerUnits.Add(unit);
        emptySlot.PlayerUnit = unit;
        unit.transform.SetParent(transform);
    }
    public void AddUnit(PlayerUnit unit, GroupSlot slot)
    {
        unit.SetIcon(GetIcon());
        _playerUnits.Add(unit);
        slot.PlayerUnit = unit;
        unit.transform.SetParent(transform);
    }

    public void RemoveUnit(PlayerUnit playerUnit)
    {
        _unitsToGroupSlots.Remove(playerUnit);
        _playerUnits.Remove(playerUnit);
        _icons.Add(playerUnit.Icon);
    }

    public Sprite GetIcon()
    {
        var icon = _icons.GetRandomElement();
        _icons.Remove(icon);
        return icon;
    }

    public void RestoreSave(GroupSave groupSave)
    {
        GroupSlots[0].RestoreSave(groupSave.playerUnitState1);
        GroupSlots[1].RestoreSave(groupSave.playerUnitState2);
        GroupSlots[2].RestoreSave(groupSave.playerUnitState3);
        GroupSlots[3].RestoreSave(groupSave.playerUnitState4);
        GroupSlots[4].RestoreSave(groupSave.playerUnitState5);
        GroupSlots[5].RestoreSave(groupSave.playerUnitState6);
    }
}