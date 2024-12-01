using System;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GridSystemVisualSingle : MonoBehaviour
{
    [SerializeField] private Image _image;


    public void ColorPossible()
    {
        _image.color = DataHolder.Instance.GetGridColor(GridCellState.Possible);
    }

    public void ColorImpossible()
    {
        _image.color = DataHolder.Instance.GetGridColor(GridCellState.Impossible);
    }

    public void ColorFree()
    {
        _image.color = DataHolder.Instance.GetGridColor(GridCellState.Free);
    }

    public void ColorOccupied()
    {
        _image.color = DataHolder.Instance.GetGridColor(GridCellState.Occupied);
    }
    public void ColorTest(Color color)
    {
        _image.color = color;
    }
}