using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "ConsumableItemData", menuName = "ScriptableObjects/ConsumableItemData")]
public class ConsumableItemData : ScriptableObject
{
    [SerializeField] private UniversalCharacteristicsStruct _сharacteristics;
    public UniversalCharacteristicsStruct Сharacteristics => _сharacteristics;
}