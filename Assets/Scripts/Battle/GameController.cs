using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;
using YG;
using YG.Utils.LB;

public class GameController : MonoSingleton<GameController>
{
    [SerializeField] private NextStageButtonUI _nextStageButton;
    [SerializeField] private Group _group;
    [SerializeField] private AdShower _adShower;
    private Vector3 _stageOffset = new(0, 0, 35f);
    public int CurrentStageIndex { get; private set; }
    public int CurrentStageSetIndex { get; private set; }
    private float _startStageDelay = 1f;
    public BiomeType BiomeType => CurrentStagesSet.BiomeType;
    public Stage CurrentStage { get; private set; }
    public StagesSet CurrentStagesSet { get; private set; }
    public bool IsCompletedStage { get; private set; }
    public bool IsGameActive { get; private set; } = true;
    private Queue<Stage> _stagesForDestroy = new Queue<Stage>();

    public event Action OnStageChanged;
    public event Action OnStageStarted;
    public event Action OnStageCompleted;
    public event Action OnGameOver;


    private void Start()
    {
        StartCoroutine(StartSecondFrame());
        // MoveToFirstStage();
    }

    private IEnumerator StartSecondFrame()
    {
        yield return null;
        MoveToFirstStage();
    }

    private void OnEnable()
    {
        _group.OnStageStartTriggered += Group_OnStageStartTriggered;
        _group.OnAllUnitsDied += Group_OnAllUnitsDied;
        _nextStageButton.Button.onClick.AddListener(MoveToNextStage);
    }

    private void OnDisable()
    {
        _group.OnStageStartTriggered -= Group_OnStageStartTriggered;
        _group.OnAllUnitsDied -= Group_OnAllUnitsDied;
        _nextStageButton.Button.onClick.RemoveListener(MoveToNextStage);
    }

    private void Group_OnStageStartTriggered()
    {
        StartCoroutine(StartStageDelayed());
    }

    private void Group_OnAllUnitsDied()
    {
        GameOver();
    }

    private void MoveToFirstStage()
    {
        CurrentStagesSet = StagesSet.CreateFirst();
        CurrentStageIndex++;
        CurrentStageSetIndex++;
        CurrentStage = StageFactory.Instance.Create(CurrentStagesSet.GetStageType(),
            _group.GroupPoint.transform.position + _stageOffset, BiomeType);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        _stagesForDestroy.Enqueue(CurrentStage);
        IsCompletedStage = false;
        OnStageChanged?.Invoke();
    }

    private void MoveToNextStage()
    {
        if (CurrentStage is not null)
        {
            CurrentStage.OnStageCompleted -= CurrentStageOnStageCompleted;
        }

        if (CurrentStagesSet is null || CurrentStagesSet.IsStageSetEnded())
        {
            _adShower.ShowAd();
            CurrentStagesSet = StagesSet.Create();
            CurrentStageSetIndex++;
        }

        CurrentStageIndex++;
        CurrentStage = StageFactory.Instance.Create(CurrentStagesSet.GetStageType(),
            CurrentStage.transform.position + _stageOffset, BiomeType);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        _stagesForDestroy.Enqueue(CurrentStage);
        if (_stagesForDestroy.Count >= 4)
        {
            Destroy(_stagesForDestroy.Dequeue().gameObject);
        }

        IsCompletedStage = false;
        OnStageChanged?.Invoke();
    }

    private IEnumerator StartStageDelayed()
    {
        yield return new WaitForSeconds(_startStageDelay);
        CurrentStage.StartStage();
        OnStageStarted?.Invoke();
    }

    private void CurrentStageOnStageCompleted()
    {
        IsCompletedStage = true;
        OnStageCompleted?.Invoke();
    }

    private void GameOver()
    {
        if (CurrentStageIndex > YG2.saves.MaxStageCount)
        {
            YG2.saves.MaxStageCount = CurrentStageIndex;
            YG2.SetLeaderboard("MaxStageReachLeaderboard", CurrentStageIndex);
        }

        IsGameActive = false;
        OnGameOver?.Invoke();
    }
}