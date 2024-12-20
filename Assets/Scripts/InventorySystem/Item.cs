using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;


public class Item : MonoBehaviour
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    // [SerializeField] private GridItemData _gridItemData;
    private ItemData _itemData;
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
    public ItemData ItemData => _itemData;
    public int Width => _itemData.Width;
    public int Height => _itemData.Height;
    public SerializedArray<bool>[] Grid => _itemData.Grid;
    public bool IsSelected { get; private set; }
    public Image Image => _image;
    public ItemCharacteristics Characteristics => _itemData.LevelCharacteristics[Level];

    public class GridItemMovedEventArgs : EventArgs
    {
        public GridSystem fromGridSystem;
        public GridSystem toGridSystem;
        public GridPosition fromGridPosition;
        public GridPosition toGridPosition;
        public ItemData itemData;
    }

    public static event EventHandler<GridItemMovedEventArgs> AnyGridItemMoved;
    public static event EventHandler<GridItemMovedEventArgs> AnyGridItemPlaced;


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


    private void CheckData()
    {
        if (_itemData.Grid.Length != _itemData.Width ||
            _itemData.Grid.Any(column => column.Length != _itemData.Height))
        {
            throw new Exception("Wrong data");
        }
    }


    public void TestInvoke(GridItemMovedEventArgs gridItemMovedEventArgs)
    {
        AnyGridItemMoved?.Invoke(this, gridItemMovedEventArgs);
    }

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

    public bool TryMerge(Item item)
    {
        if (item.ItemData != _itemData || item.Level != Level) return false;
        ChangeLevel(Level + 1);

        Destroy(item.gameObject);
        return true;
    }

    public void ChangeLevel(int newLevel)
    {
        Level = newLevel;
        foreach (var image in _cellsImages)
        {
            image.color = DataHolder.Instance.GetGridItemColor(Level);
        }
    }

    public void SetLastGridPosition(GridSystem gridSystem, GridPosition gridPosition)
    {
        LastGridSystem = gridSystem;
        LastGridPosition = gridPosition;
    }

    public void Initialise(ItemData itemData)
    {
        _itemData = itemData;
        CheckData();
        Visualize();

        _image.sprite = _itemData.Image;
        _image.rectTransform.sizeDelta = new Vector2(Width, Height) * CellSize;
    }

    public void Initialise(ItemData itemData, int level)
    {
        Initialise(itemData);
        ChangeLevel(level);
    }
}