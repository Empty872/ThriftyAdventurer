using System;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "GridItemData", menuName = "ScriptableObjects/GridItemData")]
public class GridItemData : ScriptableObject
{
    [SerializeField] private int _width;
    [SerializeField] private int _height;
    [SerializeField] private SerializedArray<bool>[] _grid;
    [SerializeField] private Side _dragSide;
    [SerializeField] private Sprite _image;
    [SerializeField] private EquipmentType _type;
    public EquipmentType Type => _type;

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