using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    [SerializeField] private List<BattleStage> _battleStages;
    private int _currentStageIndex;
    public BattleStage CurrentStage => _battleStages[_currentStageIndex];
    public event Action OnStageChanged;
    public event Action OnStageStarted;

    private void Start()
    {
        MoveToFirstStage();
    }

    private void OnEnable()
    {
        Player.Instance.OnEndMoving += Player_OnEndMoving;
    }

    private void Player_OnEndMoving()
    {
        StartStage();
    }

    // private void MoveToFirstStage
    private void MoveToFirstStage()
    {
        CurrentStage.OnStageCompleted += CurrentStage_OnStageCompleted;
        OnStageChanged?.Invoke();
    }

    private void MoveToNextStage()
    {
        CurrentStage.OnStageCompleted -= CurrentStage_OnStageCompleted;
        _currentStageIndex++;
        CurrentStage.OnStageCompleted += CurrentStage_OnStageCompleted;
        OnStageChanged?.Invoke();
    }

    private void StartStage()
    {
        CurrentStage.StartStage();
        OnStageStarted?.Invoke();
    }

    private void CurrentStage_OnStageCompleted()
    {
        MoveToNextStage();
    }
}