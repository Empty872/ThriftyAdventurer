using System;
using DefaultNamespace.Battle;
using UnityEngine;

public abstract class Stage : MonoBehaviour
{
    [SerializeField] private Transform _pointForPlayer;
    protected BiomeType _biomeType;
    public Transform PointForPlayer => _pointForPlayer;
    public event Action OnStageCompleted;


    protected void CompleteStage()
    {
        OnStageCompleted?.Invoke();
    }

    public abstract void StartStage();
    public abstract StageType GetStageType();

    public virtual void Initialize(BiomeType biomeType)
    {
        _biomeType = biomeType;
    }
}