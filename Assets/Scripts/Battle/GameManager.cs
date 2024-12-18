using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameManager : MonoSingleton<GameManager>
{
    [SerializeField] private List<Stage> _stages;
    [SerializeField] private NextStageButtonUI _nextStageButton;
    private int _currentStageIndex;
    public Stage CurrentStage => _stages[_currentStageIndex];
    public event Action OnStageChanged;
    public event Action OnStageStarted;
    public event Action OnStageCompleted;

    private void Start()
    {
        MoveToFirstStage();
    }

    private void OnEnable()
    {
        Player.Instance.OnStageStartTriggered += Player_OnStageStartTriggered;
        _nextStageButton.Button.onClick.AddListener(MoveToNextStage);
        
    }

    private void Player_OnStageStartTriggered()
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
        OnStageCompleted?.Invoke();
    }
}