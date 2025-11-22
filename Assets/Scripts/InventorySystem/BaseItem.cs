using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;
using UnityEngine.UI;


public class BaseItem : MonoBehaviour
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    [SerializeField] private BaseItemData _itemData;
    [SerializeField] private Image _image;
    // [SerializeField] private BaseItem _prefab;
    private RectTransform _rectTransform;
    private List<Image> _cellsImages = new();
    private List<Transform> _cells = new();
    public List<Transform> Cells => _cells;
    public GridSystem LastGridSystem { get; private set; }
    public GridPosition LastGridPosition { get; private set; }
    public float CellSize => LevelGrid.Instance.CellSize;
    public BaseItemData ItemData => _itemData;
    public int Width => _itemData.Width;
    public int Height => _itemData.Height;
    public BoolMatrix Grid => _itemData.Grid;
    public bool IsSelected { get; private set; }
    public Image Image => _image;
    // public BaseItem Prefab => _itemData.BaseItemPrefab;

    public class GridItemMovedEventArgs : EventArgs
    {
        public GridSystem FromGridSystem;
        public GridSystem ToGridSystem;
        public GridPosition FromGridPosition;
        public GridPosition ToGridPosition;
        public BaseItemData ItemData;
    }

    public static event EventHandler<GridItemMovedEventArgs> AnyItemMoved;
    public static event EventHandler<GridItemMovedEventArgs> AnyItemPlaced;


    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        Initialise(_itemData);
    }

    private void Visualize()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Grid[x][y] is false) continue;
                var cell = Instantiate(_gridSystemVisualSinglePrefab,
                    transform);
                cell.localPosition = new Vector3(x - (float)(Width - 1) / 2, y - (float)(Height - 1) / 2, 0) * CellSize;
                var rectTransform = cell.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(CellSize, CellSize);
                _image.transform.SetAsLastSibling();
                var image = cell.GetComponentInChildren<Image>();
                _cells.Add(cell);
                _cellsImages.Add(image);
            }
        }
    }


    public void OnAnyItemMovedInvoke(GridItemMovedEventArgs gridItemMovedEventArgs)
    {
        AnyItemMoved?.Invoke(this, gridItemMovedEventArgs);
    }

    public void OnAnyItemPlacedInvoke(GridItemMovedEventArgs gridItemMovedEventArgs)
    {
        AnyItemPlaced?.Invoke(this, gridItemMovedEventArgs);
    }

    public GridPosition GetStartGridPosition()
    {
        var worldPosition = (Vector2)transform.position -
                            new Vector2(Width - 1, Height - 1) * LevelGrid.GetScaledCellSize() / 2;
        // Debug.Log(worldPosition);
        var gridSystem = LevelGrid.Instance.GetGridSystem(worldPosition);
        if (gridSystem is null) return new GridPosition(-100, -100);
        return gridSystem.GetGridPosition(worldPosition);
    }

    public Vector2 GetGridOffset()
    {
        return _itemData.DragSide switch
        {
            Side.Center => Vector2.zero,
            Side.Left => Vector2.left * (Width - 1) / 2 * CellSize,
            Side.Right => Vector2.right * (Width - 1) / 2 * CellSize,
            Side.Bottom => Vector2.down * (Width - 1) / 2 * CellSize,
            Side.Top => Vector2.up * (Width - 1) / 2 * CellSize,
            Side.LeftBottom => (Vector2.left * (Width - 1) + Vector2.down * (Height - 1)) / 2 * CellSize,
            Side.LeftTop => (Vector2.left * (Width - 1) + Vector2.up * (Height - 1)) / 2 * CellSize,
            Side.RightBottom => (Vector2.right * (Width - 1) + Vector2.down * (Height - 1)) / 2 * CellSize,
            Side.RightTop => (Vector2.right * (Width - 1) + Vector2.up * (Height - 1)) / 2 * CellSize,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public void Visualise(Color color)
    {
        foreach (var image in _cellsImages)
        {
            color.a = 0.5f;
            image.color = color;
        }
    }

    public void SetLastGridData(GridSystem gridSystem, GridPosition gridPosition)
    {
        LastGridSystem = gridSystem;
        LastGridPosition = gridPosition;
    }

    private void Initialise(BaseItemData itemData)
    {
        _itemData = itemData;
        Visualize();

        _image.sprite = _itemData.Image;
        _rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
        // _image.rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
    }
}