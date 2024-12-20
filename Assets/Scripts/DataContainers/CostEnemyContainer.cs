using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CostEnemyContainer", menuName = "ScriptableObjects/CostEnemyContainer")]
public class CostEnemyContainer : ScriptableDataContainer<int, List<Enemy>>
{
}