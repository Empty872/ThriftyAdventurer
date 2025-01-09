using UnityEngine;

[CreateAssetMenu(fileName = "ChestChanceContainer", menuName = "ScriptableObjects/ChestChanceContainer")]
public class ChestChanceContainer : ScriptableDataContainer<ChestData, int>
{
    public ChestData GetRandomChest() => Dictionary.GetRandomElement();
}