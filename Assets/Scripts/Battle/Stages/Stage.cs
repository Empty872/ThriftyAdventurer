using System;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle;
using UnityEngine;

public abstract class Stage : MonoBehaviour
{
    [SerializeField] private Transform _pointForPlayer;
    [SerializeField] private SerializedDictionary<BiomeType, GameObject> _environments;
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
        foreach (var pair in _environments)
        {
            pair.Value.SetActive(pair.Key == _biomeType);
        }
    }
}