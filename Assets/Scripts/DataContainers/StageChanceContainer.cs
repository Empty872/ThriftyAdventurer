using UnityEngine;

[CreateAssetMenu(fileName = "StageChanceContainer", menuName = "ScriptableObjects/StageChanceContainer")]
public class StageChanceContainer : ScriptableDataContainer<StageType, int>
{
    // public ChestData GetRandomChest() => Dictionary.GetRandomElement();
}