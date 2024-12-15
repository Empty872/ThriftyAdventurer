using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public class GridSystem
{
    public int Height { get; private set; }
    public int Width { get; private set; }
    public float CellSize { get; private set; }
    private GridCell[,] _gridCellsArray;
    private GridSystemVisual _gridSystemVisual;
    public bool IsActive { get; private set; }

    public GridSystem(int width, int height, float cellSize, GridSystemVisual gridSystemVisual)
    {
        Height = height;
        Width = width;
        CellSize = cellSize;
        _gridCellsArray = new GridCell[width, height];
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var gridPosition = new GridPosition(x, y);
                _gridCellsArray[x, y] = new GridCell(gridPosition);
            }
        }

        _gridSystemVisual = gridSystemVisual;
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition)
    {
        return new Vector2(gridPosition.x - (float)Width / 2, gridPosition.y - (float)Height / 2) * CellSize +
               new Vector2(CellSize / 2, CellSize / 2);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition)
    {
        var trueWorldPosition = worldPosition - _gridSystemVisual.PivotPosition;
        return new GridPosition(Mathf.RoundToInt(trueWorldPosition.x / CellSize),
            Mathf.RoundToInt(trueWorldPosition.y / CellSize));
    }


    public GridCell GetGridCell(GridPosition gridPosition)
    {
        return _gridCellsArray[gridPosition.x, gridPosition.y];
    }

    public GridCell GetGridCell(Vector3 worldPosition)
    {
        return GetGridCell(GetGridPosition(worldPosition));
    }

    public bool IsValidGridPosition(GridPosition gridPosition)
    {
        return gridPosition.x >= 0 && gridPosition.y >= 0 && gridPosition.x < Width && gridPosition.y < Height;
    }

    public void SetGridItem(GridPosition gridPosition, GridItem gridItem)
    {
        for (int x = 0; x < gridItem.Width; x++)
        {
            for (int y = 0; y < gridItem.Height; y++)
            {
                if (gridItem.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                var gridCell = GetGridCell(newGridPosition);
                gridCell.SetGridItem(gridItem);
            }
        }

        gridItem.SetLastGridPosition(this, gridPosition);
        gridItem.transform.position = GetTrueWorldPosition(gridPosition) +
                                      new Vector3(gridItem.Width - 1, gridItem.Height - 1, 0) * CellSize / 2;
    }

    // public bool TryPlaceGridItem(Vector2 mousePosition, GridItem gridItem)
    // public bool TryPlaceGridItem(GridItem gridItem)
    // {
    //     var gridPosition = gridItem.GetStartGridPosition();
    //     // var gridPosition = LevelGrid.Instance.GetGridPosition(mousePosition - gridItem.GetGridOffset() -
    //     //                                                       new Vector2((float)gridItem.Width / 2, (float)gridItem.Height / 2) *
    //     //                                                          CellSize);
    //     var canBePlaced = true;
    //     for (int x = 0; x < gridItem.Width; x++)
    //     {
    //         for (int y = 0; y < gridItem.Height; y++)
    //         {
    //             if (gridItem.Grid[x][y] is false) continue;
    //             var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
    //             if (!IsValidGridPosition(newGridPosition) ||
    //                 GetGridCell(newGridPosition).GridItem != null
    //                )
    //             {
    //                 canBePlaced = false;
    //                 break;
    //             }
    //         }
    //
    //         if (!canBePlaced) break;
    //     }
    //
    //     if (canBePlaced)
    //     {
    //         SetGridItem(gridPosition, gridItem);
    //     }
    //
    //     return canBePlaced;
    // }

    public bool TryPlaceGridItem(GridPosition gridPosition, GridItem gridItem)
    {
        var canBePlaced = true;
        for (int x = 0; x < gridItem.Width; x++)
        {
            for (int y = 0; y < gridItem.Height; y++)
            {
                if (gridItem.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (!IsValidGridPosition(newGridPosition) ||
                    GetGridCell(newGridPosition).GridItem != null
                   )
                {
                    canBePlaced = false;
                    break;
                }
            }

            if (!canBePlaced) break;
        }

        if (canBePlaced)
        {
            SetGridItem(gridPosition, gridItem);
        }

        return canBePlaced;
    }

    public bool TryMergeGridItem(GridPosition gridPosition, GridItem gridItem, GridItem placedGridItem)
    {
        if (placedGridItem.GetStartGridPosition() == gridPosition)
        {
            return placedGridItem.TryMerge(gridItem);
        }

        return false;
    }

    public bool TryUseGridItem(GridItem gridItem)
    {
        var gridPosition = gridItem.GetStartGridPosition();
        if (!IsValidGridPosition(gridPosition)) return false;
        var placedItem = GetGridItem(gridPosition);
        return placedItem is null
            ? TryPlaceGridItem(gridPosition, gridItem)
            : TryMergeGridItem(gridPosition, gridItem, placedItem);
    }

    public GridItem GetGridItem(GridPosition gridPosition) => GetGridCell(gridPosition).GridItem;

    public GridItem TakeGridItem(GridPosition gridPosition)
    {
        var gridItem = GetGridItem(gridPosition);
        var startGridPosition = gridItem.GetStartGridPosition();

        for (int x = 0; x < gridItem.Width; x++)
        {
            for (int y = 0; y < gridItem.Height; y++)
            {
                if (gridItem.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(startGridPosition.x + x, startGridPosition.y + y);
                var gridCell = GetGridCell(newGridPosition);
                gridCell.SetGridItem(null);
            }
        }

        return gridItem;
    }

    public Vector3 GetTrueWorldPosition(GridPosition gridPosition) =>
        _gridSystemVisual.Center + GetWorldPosition(gridPosition);

    public void SpawnGridItem(GridItem gridItem)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var gridPosition = new GridPosition(x, y);
                if (TryPlaceGridItem(gridPosition, gridItem)) return;
            }
        }

        throw new Exception($"Grid item wasn't spawned");
    }

    public void Clear()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var gridItem = GetGridItem(new GridPosition(x, y));
                if (gridItem is not null)
                {
                    Object.Destroy(gridItem.gameObject);
                    _gridCellsArray[x, y].SetGridItem(null);
                }
            }
        }
    }

    public void SetActive(bool value)
    {
        IsActive = value;
    }
}