using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GridSystemVisual : MonoSingleton<GridSystemVisual>
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    [SerializeField] private Transform _gridCellParent;
    private GridSystemVisualSingle[,] _gridSystemVisualSingleArray;
    public Transform GridCellParent => _gridCellParent;
    public Vector3 Center => _gridCellParent.position;
    public Vector3 PivotPosition => Center -
                                    new Vector3((float)(LevelGrid.Instance.Width-1) / 2,
                                        (float)(LevelGrid.Instance.Height -1) / 2,
                                        0) * LevelGrid.Instance.CellSize;

    private void OnEnable()
    {
        GridItem.AnyGridItemMoved += GridItemOnAnyGridItemMoved;
        GridItem.AnyGridItemPlaced += GridItemOnAnyGridItemPlaced;
    }

    private void GridItemOnAnyGridItemMoved(object sender, GridItem.GridItemMovedEventArgs e)
    {
        ColorFree(e.fromGridPosition, e.gridItemData);
        ColorPossibility(e.toGridPosition, e.gridItemData);
    }

    private void GridItemOnAnyGridItemPlaced(object sender, GridItem.GridItemMovedEventArgs e)
    {
        ColorFree(e.fromGridPosition, e.gridItemData);
        ColorOccupied(e.toGridPosition, e.gridItemData);
    }

    private void Start()
    {
        _gridSystemVisualSingleArray = new GridSystemVisualSingle[LevelGrid.Instance.Width, LevelGrid.Instance.Height];
        for (var x = 0; x < LevelGrid.Instance.Width; x++)
        {
            for (var y = 0; y < LevelGrid.Instance.Height; y++)
            {
                var gridPosition = new GridPosition(x, y);
                _gridSystemVisualSingleArray[x, y] = Instantiate(_gridSystemVisualSinglePrefab,
                    LevelGrid.Instance.GetTrueWorldPosition(gridPosition),
                    Quaternion.identity).GetComponent<GridSystemVisualSingle>();
                _gridSystemVisualSingleArray[x, y].transform.SetParent(_gridCellParent);
            }
        }
    }

    public void ColorPossibility(GridPosition gridPosition, GridItemData gridItemData)
    {
        for (int x = 0; x < gridItemData.Width; x++)
        {
            for (int y = 0; y < gridItemData.Height; y++)
            {
                if (gridItemData.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (LevelGrid.Instance.IsValidGridPosition(newGridPosition))
                {
                    var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                    if (LevelGrid.Instance.GetGridCell(newGridPosition).GridItem != null)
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

    public void ColorOccupied(GridPosition gridPosition, GridItemData gridItemData)
    {
        for (int x = 0; x < gridItemData.Width; x++)
        {
            for (int y = 0; y < gridItemData.Height; y++)
            {
                if (gridItemData.Grid[x][y] is false) continue;
                var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                grid.ColorOccupied();
            }
        }
    }

    public void ColorTest(GridPosition gridPosition)
    {
        for (int x = -1; x < 2; x++)
        {
            for (int y = -1; y < 2; y++)
            {
                var newGridPosition = new GridPosition(gridPosition.x+x, gridPosition.y+y);
                if (LevelGrid.Instance.IsValidGridPosition(newGridPosition))
                {
                    _gridSystemVisualSingleArray[newGridPosition.x, newGridPosition.y].ColorTest(Color.white);
                }
            }
        }
        _gridSystemVisualSingleArray[gridPosition.x, gridPosition.y].ColorTest(Color.cyan);
    }
    public void ColorTestAll()
    {
        foreach (var element in _gridSystemVisualSingleArray)
        {
            element.ColorTest(Color.white);
        }
        
    }

    public void ColorFree(GridPosition gridPosition, GridItemData gridItemData)
    {
        for (int x = 0; x < gridItemData.Width; x++)
        {
            for (int y = 0; y < gridItemData.Height; y++)
            {
                if (gridItemData.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (LevelGrid.Instance.IsValidGridPosition(newGridPosition))
                {
                    var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                    if (LevelGrid.Instance.GetGridCell(newGridPosition).GridItem != null)
                    {
                        grid.ColorOccupied();
                    }
                    else
                    {
                        grid.ColorFree();
                    }
                }
            }
        }
    }
}