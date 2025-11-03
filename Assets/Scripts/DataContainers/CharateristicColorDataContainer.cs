using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacteristicColorContainer",
    menuName = "ScriptableObjects/CharacteristicColorContainer")]
public class CharacteristicColorContainer : ScriptableDataContainer<CharacteristicColor, Color>
{
}