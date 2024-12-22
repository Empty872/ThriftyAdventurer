using System;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "GridItemData", menuName = "ScriptableObjects/GridItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private int _width;
    [SerializeField] private int _height;
    [SerializeField] private SerializedArray<bool>[] _grid;
    [SerializeField] private Side _dragSide;
    [SerializeField] private Sprite _image;
    [SerializeField] private EquipmentType _equipmentType;
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private SerializedDictionary<int, ItemCharacteristics> _levelCharacteristics;
    public string Name => _name;
    public SerializedDictionary<int, ItemCharacteristics> LevelCharacteristics => _levelCharacteristics;
    public EquipmentType EquipmentType => _equipmentType;
    public WeaponType WeaponType => _weaponType;

    // [SerializeField] private Color _color;
    public Side DragSide => _dragSide;
    public int Width => _width;
    public int Height => _height;
    public SerializedArray<bool>[] Grid => _grid;
    public Sprite Image => _image;
    // public Color Color => _color;
}

[Serializable]
public class SerializedArray<T>
{
    [SerializeField] private T[] _array;
    public int Length => _array.Length;

    public T this[int i] => _array[i];
}