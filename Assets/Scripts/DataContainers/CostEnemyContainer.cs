using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle;
using UnityEngine;

[CreateAssetMenu(fileName = "CostEnemyContainer", menuName = "ScriptableObjects/CostEnemyContainer")]
public class CostEnemyContainer : ScriptableDataContainer<BiomeType, SerializedDictionary<int, List<Enemy>>>
{
}