using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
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
            _playerUnits.Remove(playerUnit);
            _icons.Add(playerUnit.Icon);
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

    public Sprite GetIcon()
    {
        var icon = _icons.GetRandomElement();
        _icons.Remove(icon);
        return icon;
    }
}