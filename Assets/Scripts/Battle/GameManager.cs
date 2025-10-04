using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    // [SerializeField] private List<Stage> _stages;
    [SerializeField] private PlayerUnit playerUnit;
    public PlayerUnit PlayerUnit => playerUnit;
    [SerializeField] private NextStageButtonUI _nextStageButton;
    private Vector3 _stageOffset = new(0, 0, 35f);
    public int CurrentStageIndex { get; private set; }
    private float _startStageDelay = 1f;
    public Stage CurrentStage { get; private set; }
    // public Stage _сurrentStage => _stages[CurrentStageIndex];
    public event Action OnStageChanged;
    public event Action OnStageStarted;
    public event Action OnStageCompleted;


    private void Start()
    {
        MoveToFirstStage();
    }

    private void OnEnable()
    {
        PlayerUnit.OnStageStartTriggered += PlayerUnitOnStageStartTriggered;
        _nextStageButton.Button.onClick.AddListener(MoveToNextStage);
    }

    private void PlayerUnitOnStageStartTriggered()
    {
        StartCoroutine(StartStageDelayed());
    }

    // private void MoveToFirstStage
    private void MoveToFirstStage()
    {
        CurrentStageIndex++;
        CurrentStage = StageFactory.Instance.CreateRandomStage(PlayerUnit.transform.position + _stageOffset);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        OnStageChanged?.Invoke();
    }

    private void MoveToNextStage()
    {
        CurrentStage.OnStageCompleted -= CurrentStageOnStageCompleted;
        CurrentStageIndex++;
        CurrentStage = StageFactory.Instance.CreateRandomStage(CurrentStage.transform.position + _stageOffset);
        CurrentStage.OnStageCompleted += CurrentStageOnStageCompleted;
        OnStageChanged?.Invoke();
    }

    // private void StartStage()
    // {
    //     CurrentStage.StartStage();
    //     OnStageStarted?.Invoke();
    // }
    private IEnumerator StartStageDelayed()
    {
        yield return new WaitForSeconds(_startStageDelay);
        CurrentStage.StartStage();
        OnStageStarted?.Invoke();
    }

    private void CurrentStageOnStageCompleted()
    {
        OnStageCompleted?.Invoke();
    }
}