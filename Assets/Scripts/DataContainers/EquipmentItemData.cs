using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "EquipmentItemData", menuName = "ScriptableObjects/EquipmentItemData")]
public class EquipmentItemData : ScriptableObject
{
    [SerializeField] private EquipmentType _equipmentType;
    [SerializeField] private List<EquipmentSlotType> _extraSlots;
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private SerializedDictionary<int, ItemCharacteristics> _levelCharacteristics;
    public SerializedDictionary<int, ItemCharacteristics> LevelCharacteristics => _levelCharacteristics;
    public EquipmentType EquipmentType => _equipmentType;
    public List<EquipmentSlotType> ExtraSlots => _extraSlots;
    public WeaponType WeaponType => _weaponType;
}