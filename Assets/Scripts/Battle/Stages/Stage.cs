using System;
using UnityEngine;

public abstract class Stage : MonoBehaviour
{
    [SerializeField] private Transform _pointForPlayer;
    public Transform PointForPlayer => _pointForPlayer;
    public event Action OnStageCompleted;


    protected void CompleteStage()
    {
        OnStageCompleted?.Invoke();
    }

    public abstract void StartStage();
    public abstract StageType GetStageType();
    public abstract void Initialize();
}