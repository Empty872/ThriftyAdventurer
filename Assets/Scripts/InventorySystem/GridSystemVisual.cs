using System;
using UnityEngine;
using UnityEngine.UI;

public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    [SerializeField] private GridLayoutGroup _gridLayoutGroup;
    [SerializeField] private RectTransform _gridLayoutGroupRectTransform;

    private GridSystem _gridSystem;

    public GridSystemVisualSingle[,] GridSystemVisualSingleArray { get; private set; }

    public Vector3 Center => _gridLayoutGroup.transform.position;
    public Vector3 PivotPosition => Center -
                                    new Vector3((float)(_gridSystem.Width - 1) / 2,
                                        (float)(_gridSystem.Height - 1) / 2,
                                        0) * LevelGrid.GetScaledCellSize();

    private void OnEnable()
    {
        BaseItem.AnyItemMoved += ItemOnAnyItemMoved;
        BaseItem.AnyItemPlaced += ItemOnAnyItemPlaced;
    }

    private void OnDisable()
    {
        BaseItem.AnyItemMoved -= ItemOnAnyItemMoved;
        BaseItem.AnyItemPlaced -= ItemOnAnyItemPlaced;
    }

    private void ItemOnAnyItemMoved(object sender, BaseItem.GridItemMovedEventArgs e)
    {
        if (e.FromGridSystem == _gridSystem) ColorFree(e.FromGridPosition, e.ItemData);
        if (e.ToGridSystem == _gridSystem) ColorPossibility(e.ToGridPosition, e.ItemData);
    }

    private void ItemOnAnyItemPlaced(object sender, BaseItem.GridItemMovedEventArgs e)
    {
        if (e.FromGridSystem == _gridSystem) ColorFree(e.FromGridPosition, e.ItemData);
        if (e.ToGridSystem == _gridSystem) ColorFree(e.ToGridPosition, e.ItemData);
    }

    private void Start()
    {
        // _gridSystemVisualSingleArray = new GridSystemVisualSingle[_gridSystem.Width, _gridSystem.Height];
        // for (var x = 0; x < _gridSystem.Width; x++)
        // {
        //     for (var y = 0; y < _gridSystem.Height; y++)
        //     {
        //         var gridPosition = new GridPosition(x, y);
        //         _gridSystemVisualSingleArray[x, y] = Instantiate(_gridSystemVisualSinglePrefab,
        //             _gridSystem.GetTrueWorldPosition(gridPosition),
        //             Quaternion.identity).GetComponent<GridSystemVisualSingle>();
        //         _gridSystemVisualSingleArray[x, y].transform.SetParent(_gridCellParent);
        //     }
        // }
    }

    public void ColorPossibility(GridPosition gridPosition, BaseItemData itemData)
    {
        for (int x = 0; x < itemData.Width; x++)
        {
            for (int y = 0; y < itemData.Height; y++)
            {
                if (itemData.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (_gridSystem.IsValidGridPosition(newGridPosition))
                {
                    var grid = GridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                    if (_gridSystem.GetGridCell(newGridPosition).Item != null)
                    {
                        grid.ColorImpossible();
                    }
                    else
                    {
                        grid.ColorPossible();
                    }
                }
            }
        }
    }

    public void ColorOccupied(GridPosition gridPosition, BaseItemData itemData)
    {
        for (int x = 0; x < itemData.Width; x++)
        {
            for (int y = 0; y < itemData.Height; y++)
            {
                if (itemData.Grid[x][y] is false) continue;
                var grid = GridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                grid.ColorOccupied();
            }
        }
    }

    public void ColorFree(GridPosition gridPosition, BaseItemData itemData)
    {
        for (int x = 0; x < itemData.Width; x++)
        {
            for (int y = 0; y < itemData.Height; y++)
            {
                if (itemData.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (_gridSystem.IsValidGridPosition(newGridPosition))
                {
                    var grid = GridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                    // if (_gridSystem.GetGridCell(newGridPosition).Item != null)
                    // {
                    //     grid.ColorOccupied();
                    // }
                    // else
                    // {
                    grid.ColorFree();
                    // }
                }
            }
        }
    }

    public void Visualise(GridSystem gridSystem)
    {
        _gridSystem = gridSystem;
        GridSystemVisualSingleArray = new GridSystemVisualSingle[_gridSystem.Width, _gridSystem.Height];
        _gridLayoutGroup.cellSize = new Vector2(gridSystem.CellSize, gridSystem.CellSize);
        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayoutGroup.constraintCount = _gridSystem.Width;
        for (var x = 0; x < _gridSystem.Width; x++)
        {
            for (var y = 0; y < _gridSystem.Height; y++)
            {
                var instanceTransform = Instantiate(_gridSystemVisualSinglePrefab);
                var rectTransform = instanceTransform.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector3(_gridSystem.CellSize, _gridSystem.CellSize);
                GridSystemVisualSingleArray[x, y] = instanceTransform.GetComponent<GridSystemVisualSingle>();
                // Instantiate(_gridSystemVisualSinglePrefab).
                GridSystemVisualSingleArray[x, y].transform.SetParent(_gridLayoutGroup.transform);
                rectTransform.localScale = new Vector3(1, 1, 1);
            }
        }
    }
}