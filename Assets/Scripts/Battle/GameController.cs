using System;
using System.Collections;
using System.Linq;
using DefaultNamespace.Battle;
using UnityEngine;

public class GameController : MonoSingleton<GameController>
{
    [SerializeField] private NextStageButtonUI _nextStageButton;
    [SerializeField] private Group _group;
    private Vector3 _stageOffset = new(0, 0, 35f);
    public int CurrentStageIndex { get; private set; }
    private float _startStageDelay = 1f;
    public BiomeType BiomeType { get; private set; }
    public Stage CurrentStage { get; private set; }
    public event Action OnStageChanged;
    public event Action OnStageStarted;
    public event Action OnStageCompleted;


    protected override void Awake()
    {
        BiomeType = DataHolder.Instance.CostEnemyContainer.Keys.ToList().GetRandomElement();
    }

    private void Start()
    {
        MoveToFirstStage();
    }

    private void OnEnable()
    {
        _group.OnStageStartTriggered += Group_OnStageStartTriggered;
        _nextStageButton.Button.onClick.AddListener(MoveToNextStage);
    }

    private void Group_OnStageStartTriggered()
    {
        StartCoroutine(StartStageDelayed());
    }

    // private void MoveToFirstStage
    private void MoveToFirstStage()
    {
        CurrentStageIndex++;
        CurrentStage = StageFactory.Instance.CreateRandomStage(_group.GroupPoint.transform.position + _stageOffset);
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