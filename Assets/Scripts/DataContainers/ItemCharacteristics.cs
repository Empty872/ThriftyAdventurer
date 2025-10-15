using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemCharacteristics", menuName = "ScriptableObjects/ItemCharacteristics")]
public class ItemCharacteristics : ScriptableObject
{
    [SerializeField] private UniversalCharacteristicsStruct characteristicsStruct;
    public UniversalCharacteristicsStruct CharacteristicsStruct => characteristicsStruct;
}