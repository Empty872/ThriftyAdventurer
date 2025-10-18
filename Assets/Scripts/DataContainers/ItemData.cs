using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "GridItemData", menuName = "ScriptableObjects/GridItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private BoolMatrix boolMatrix;
    [SerializeField] private Side _dragSide;
    [SerializeField] private Sprite _image;
    [SerializeField] private EquipmentType _equipmentType;
    [SerializeField] private List<EquipmentSlotType> _extraSlots;
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private SerializedDictionary<int, ItemCharacteristics> _levelCharacteristics;
    public string Name => _name;
    public SerializedDictionary<int, ItemCharacteristics> LevelCharacteristics => _levelCharacteristics;
    public EquipmentType EquipmentType => _equipmentType;
    public List<EquipmentSlotType> ExtraSlots => _extraSlots;
    public WeaponType WeaponType => _weaponType;

    public Side DragSide => _dragSide;
    public int Width => boolMatrix.Width;
    public int Height => boolMatrix.Height;
    public BoolMatrix Grid => boolMatrix;
    public Sprite Image => _image;
}