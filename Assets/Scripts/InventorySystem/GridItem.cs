using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;


public class GridItem : MonoBehaviour
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    // [SerializeField] private GridItemData _gridItemData;
    private GridItemData _gridItemData;
    [SerializeField] private Image _image;
    // private int _width = 2;
    // private int _height = 2;

    // private float _cellSize = 64f;
    // private Vector3 _lastPosition;
    private List<Image> _cellsImages = new();
    public GridSystem LastGridSystem { get; private set; }
    public GridPosition LastGridPosition { get; private set; }
    public int Level { get; private set; } = 1;
    public float CellSize => LevelGrid.Instance.CellSize;
    public GridItemData GridItemData => _gridItemData;
    public int Width => _gridItemData.Width;
    public int Height => _gridItemData.Height;
    public SerializedArray<bool>[] Grid => _gridItemData.Grid;
    public bool IsSelected { get; private set; }
    public Image Image => _image;

    public class GridItemMovedEventArgs : EventArgs
    {
        public GridSystem fromGridSystem;
        public GridSystem toGridSystem;
        public GridPosition fromGridPosition;
        public GridPosition toGridPosition;
        public GridItemData gridItemData;
    }

    public static event EventHandler<GridItemMovedEventArgs> AnyGridItemMoved;
    public static event EventHandler<GridItemMovedEventArgs> AnyGridItemPlaced;


    // private void Start()
    // {
    //     CheckData();
    //     // var rectTransform = GetComponent<RectTransform>();
    //     // rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
    //     Visualize();
    //     LastGridSystem = LevelGrid.Instance.GetGridSystem(transform.position);
    //     LastGridPosition = LastGridSystem.GetGridPosition(transform.position);
    //
    //     _image.sprite = _gridItemData.Image;
    //     _image.rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
    // }

    private void Visualize()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Grid[x][y] is false) continue;
                var cell = Instantiate(_gridSystemVisualSinglePrefab,
                    transform.position + new Vector3(x - (float)(Width - 1) / 2, y - (float)(Height - 1) / 2, 0) *
                    CellSize,
                    Quaternion.identity);
                cell.SetParent(transform);
                _image.transform.SetAsLastSibling();
                // cell.GetComponent<Button>().onClick.AddListener(OnClick);
                var image = cell.GetComponentInChildren<Image>();
                image.color = DataHolder.Instance.GetGridItemColor(1);
                _cellsImages.Add(image);
            }
        }
    }

    // private void OnClick()
    // {
    //     if (!IsSelected) Take();
    //
    //     else
    //     {
    //         // if (TryMerge())
    //         TryPlace(InputManager.Instance.GetMouseScreenPosition() - GetGridOffset());
    //     }
    // }

    private void CheckData()
    {
        if (_gridItemData.Grid.Length != _gridItemData.Width ||
            _gridItemData.Grid.Any(column => column.Length != _gridItemData.Height))
        {
            throw new Exception("Wrong data");
        }
    }

    private void Update()
    {
        // if (IsSelected)
        // {
        //     var oldGridPosition = StartGridPosition;
        //     transform.position = InputManager.Instance.GetMouseScreenPosition() - GetGridOffset();
        //     var newGridPosition = StartGridPosition;
        //     AnyGridItemMoved?.Invoke(this,
        //         new GridItemMovedEventArgs()
        //         {
        //             fromGridPosition = oldGridPosition, toGridPosition = newGridPosition, gridItemData = _gridItemData
        //         });
        // }
    }

    public void TestInvoke(GridItemMovedEventArgs gridItemMovedEventArgs)
    {
        AnyGridItemMoved?.Invoke(this, gridItemMovedEventArgs);
    }

    // private void Place(GridPosition gridPosition)
    // {
    //     for (int x = 0; x < Width; x++)
    //     {
    //         for (int y = 0; y < Height; y++)
    //         {
    //             if (Grid[x][y] is false) continue;
    //             var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
    //             var gridCell = LevelGrid.Instance.GridSystem.GetGridCell(newGridPosition);
    //             gridCell.GridItem = this;
    //         }
    //     }
    //
    //     IsSelected = false;
    //     var oldGridPosition = StartGridPosition;
    //     LastGridPosition = gridPosition;
    //     transform.position = LevelGrid.Instance.GetTrueWorldPosition(gridPosition) +
    //                          new Vector3(Width - 1, Height - 1, 0) * CellSize / 2;
    //     AnyGridItemPlaced?.Invoke(this,
    //         new GridItemMovedEventArgs()
    //         {
    //             fromGridSystem = 
    //             fromGridPosition = oldGridPosition, toGridPosition = StartGridPosition, gridItemData = _gridItemData
    //         });
    // }
    //
    // private void Drop()
    // {
    //     IsSelected = false;
    //     var oldGridPosition = StartGridPosition;
    //     transform.position = LevelGrid.Instance.GetTrueWorldPosition(LastGridPosition);
    //     AnyGridItemMoved?.Invoke(this,
    //         new GridItemMovedEventArgs()
    //         {
    //             fromGridPosition = oldGridPosition, toGridPosition = StartGridPosition, gridItemData = _gridItemData
    //         });
    // }

    public GridPosition GetStartGridPosition()
    {
        var worldPosition = (Vector2)transform.position -
                            new Vector2(Width - 1, Height - 1) * CellSize / 2;
        var gridSystem = LevelGrid.Instance.GetGridSystem(worldPosition);
        if (gridSystem is null) return new GridPosition(-1, -1);
        return gridSystem.GetGridPosition(worldPosition);
        // {
        //     return LevelGrid.Instance.GetGridPosition((Vector2)transform.position -
        //                                               new Vector2(Width - 1, Height - 1) * CellSize / 2);
        // }
    }
    // public Vector2 MouseMountPosition => (Vector2)transform.position + GetGridOffset();

    public Vector2 GetGridOffset()
    {
        return _gridItemData.DragSide switch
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

    public bool TryMerge(GridItem item)
    {
        if (item.GridItemData != _gridItemData || item.Level != Level) return false;
        Level += 1;
        foreach (var image in _cellsImages)
        {
            image.color = DataHolder.Instance.GetGridItemColor(Level);
        }

        Destroy(item.gameObject);
        return true;
    }

    public void SetLastGridPosition(GridSystem gridSystem, GridPosition gridPosition)
    {
        LastGridSystem = gridSystem;
        LastGridPosition = gridPosition;
    }

    public void Initialise(GridItemData gridItemData)
    {
        _gridItemData = gridItemData;
        CheckData();
        // var rectTransform = GetComponent<RectTransform>();
        // rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
        Visualize();
        // LastGridSystem = LevelGrid.Instance.GetGridSystem(transform.position);
        // LastGridPosition = LastGridSystem.GetGridPosition(transform.position);

        _image.sprite = _gridItemData.Image;
        _image.rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
    }
}