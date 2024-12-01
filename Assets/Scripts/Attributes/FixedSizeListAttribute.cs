using UnityEngine;

public class FixedSizeListAttribute : PropertyAttribute
{
    public int Size { get; }

    public FixedSizeListAttribute(int size)
    {
        Size = size;
    }
}