using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "ConsumableItemData", menuName = "ScriptableObjects/ConsumableItemData")]
public class ConsumableItemData : ScriptableObject
{
    [SerializeField] private UniversalCharacteristicsStruct _сharacteristics;
    [SerializeField] private float _restoringHealthCount;
    [SerializeField, Range(0, 1)] private float _restoringHealthPercent;

    public UniversalCharacteristicsStruct Сharacteristics => _сharacteristics;
    public float RestoringHealthCount => _restoringHealthCount;
    public float RestoringHealthPercent => _restoringHealthPercent;
}