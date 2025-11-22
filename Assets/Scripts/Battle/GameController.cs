using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using DefaultNamespace.Battle;
using Saves;
using UnityEngine;
using YG;
using YG.Insides;

public class GameController : MonoSingleton<GameController>
{
    [SerializeField] private NextStageButtonUI _nextStageButton;
    [SerializeField] private Group _group;
    [SerializeField] private AdShower _adShower;
    private Vector3 _stageOffset = new(0, 0, 35f);
    public int CurrentStageIndex { get; private set; }
    public int CurrentStagesSetIndex { get; private set; }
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
        // YGInsides.LoadProgress();
        StartCoroutine(StartSecondFrame());
        // MoveToFirstStage();
    }

    private IEnumerator StartSecondFrame()
    {
        yield return null;
        if (GameStartInfo.ResumeOldGame)
        {
            var oldGameSave = YG2.saves.generalSave;
            Debug.Log(oldGameSave);
            Debug.Log(oldGameSave.moneyCount);
            Debug.Log(oldGameSave.stagesProgressSave);
            Debug.Log(oldGameSave.stagesProgressSave.currentStagesSet);
            oldGameSave.stagesProgressSave.currentStagesSet.DebugInfo();

            _group.RestoreSave(oldGameSave.groupSave);
            LevelGrid.Instance.InventoryGridSystem.RestoreSave(oldGameSave.inventorySave);
            CurrentStageIndex = oldGameSave.stagesProgressSave.currentStageIndex;
            CurrentStagesSetIndex = oldGameSave.stagesProgressSave.currentStagesSetIndex;
            CurrentStagesSet = oldGameSave.stagesProgressSave.currentStagesSet;
            MoneySystem.Instance.Money = oldGameSave.moneyCount;
            PlayerUnitsController.Instance.SetNewCurrentUnit();
            ContinueStage();
        }
        else
        {
            MoveToFirstStage();
        }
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
        CurrentStagesSetIndex++;
        CurrentStage = StageFactory.Instance.Create(CurrentStagesSet.GetNextStageType(),
            _group.GroupPoint.transform.position + _stageOffset, BiomeType);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        _stagesForDestroy.Enqueue(CurrentStage);
        IsCompletedStage = false;
        OnStageChanged?.Invoke();
        CurrentStagesSet.DebugInfo();
    }

    private void MoveToNextStage()
    {
        if (CurrentStagesSet is null || CurrentStagesSet.IsStageSetEnded())
        {
            CurrentStagesSet = StagesSet.Create();
            CurrentStagesSetIndex++;
        }

        if (CurrentStageIndex % 5 == 0)
        {
            _adShower.ShowAd();
        }

        CurrentStageIndex++;
        CurrentStage = StageFactory.Instance.Create(CurrentStagesSet.GetNextStageType(),
            CurrentStage.transform.position + _stageOffset, BiomeType);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        _stagesForDestroy.Enqueue(CurrentStage);
        if (_stagesForDestroy.Count >= 4)
        {
            Destroy(_stagesForDestroy.Dequeue().gameObject);
        }

        IsCompletedStage = false;
        OnStageChanged?.Invoke();
        YG2.saves.generalSave = GeneralSave.Create(_group, LevelGrid.Instance.InventoryGridSystem, this,
            MoneySystem.Instance.Money);
        YG2.SaveProgress();
    }

    private void ContinueStage()
    {
        CurrentStage = StageFactory.Instance.Create(CurrentStagesSet.GetCurrentStageType(),
            _group.GroupPoint.transform.position + _stageOffset, BiomeType);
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
        CurrentStage.OnStageCompleted -= CurrentStageOnStageCompleted;
        OnStageCompleted?.Invoke();
    }

    private void GameOver()
    {
        if (CurrentStageIndex > YG2.saves.maxStageCount)
        {
            YG2.saves.maxStageCount = CurrentStageIndex;
            YG2.SetLeaderboard("MaxStageReachLeaderboard", CurrentStageIndex);
        }

        YG2.saves.generalSave = null;
        YG2.SaveProgress();
        IsGameActive = false;
        Time.timeScale = 0;
        OnGameOver?.Invoke();
    }
}