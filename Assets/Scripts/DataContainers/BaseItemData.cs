using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseItemData", menuName = "ScriptableObjects/BaseItemData")]
[System.Serializable]
public class BaseItemData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private BoolMatrix boolMatrix;
    [SerializeField] private Side _dragSide;
    [SerializeField] private Sprite _image;
    [SerializeField] private BaseItem _baseItemPrefab;
    public string Name => _name;

    public Side DragSide => _dragSide;
    public int Width => boolMatrix.Width;
    public int Height => boolMatrix.Height;
    public BoolMatrix Grid => boolMatrix;
    public Sprite Image => _image;
    public BaseItem BaseItemPrefab => _baseItemPrefab;
}