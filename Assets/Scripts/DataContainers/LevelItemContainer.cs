using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelItemContainer", menuName = "ScriptableObjects/LevelItemContainer")]
public class LevelItemContainer : ScriptableDataContainer<int, List<EquipmentItem>>
{
}