using UnityEngine;

[System.Serializable]
public class BoolMatrix
{
    [SerializeField] private int _width = 3;
    [SerializeField] private int _height = 3;
    [SerializeField] private Column[] _matrix;
    public int Width => _width;
    public int Height => _height;
    public Column[] Matrix => _matrix;

    [System.Serializable] 
    public struct Column
    {
        [SerializeField] private bool[] _column;
        public bool this[int i] => _column[i];
        public int Length => _column.Length;
    }

    public Column this[int i] => Matrix[i];
}