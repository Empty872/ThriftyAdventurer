using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridSystem
{
    public int Height { get; private set; }
    public int Width { get; private set; }
    public float CellSize { get; private set; }
    private GridCell[,] _gridCellsArray;

    public GridSystem(int height, int width, float cellSize)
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
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition)
    {
        return new Vector2(gridPosition.x - (float)Width / 2, gridPosition.y - (float)Height / 2) * CellSize +
               new Vector2(CellSize / 2, CellSize / 2);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition)
    {
        var trueWorldPosition = worldPosition - GridSystemVisual.Instance.PivotPosition;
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
        return gridPosition.x >= 0 && gridPosition.y >= 0 && gridPosition.x < Height && gridPosition.y < Width;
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
                gridCell.GridItem = gridItem;
            }
        }

        gridItem.SetLastGridPosition(gridPosition);
        gridItem.transform.position = LevelGrid.Instance.GetTrueWorldPosition(gridPosition) +
                                      new Vector3(gridItem.Width - 1, gridItem.Height - 1, 0) * CellSize / 2;
    }

    // public bool TryPlaceGridItem(Vector2 mousePosition, GridItem gridItem)
    public bool TryPlaceGridItem(GridItem gridItem)
    {
        var gridPosition = gridItem.StartGridPosition;
        // var gridPosition = LevelGrid.Instance.GetGridPosition(mousePosition - gridItem.GetGridOffset() -
        //                                                       new Vector2((float)gridItem.Width / 2, (float)gridItem.Height / 2) *
        //                                                          CellSize);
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
        if (placedGridItem.StartGridPosition == gridPosition)
        {
            return placedGridItem.TryMerge(gridItem);
        }

        return false;
    }

    public bool TryUseGridItem(GridItem gridItem)
    {
        var gridPosition = gridItem.StartGridPosition;
        if (!LevelGrid.Instance.IsValidGridPosition(gridPosition)) return false;
        var placedItem = GetGridItem(gridPosition);
        return placedItem is null
            ? TryPlaceGridItem(gridPosition, gridItem)
            : TryMergeGridItem(gridPosition, gridItem, placedItem);
    }

    public GridItem GetGridItem(GridPosition gridPosition) => GetGridCell(gridPosition).GridItem;

    public GridItem TakeGridItem(GridPosition gridPosition)
    {
        var gridItem = GetGridItem(gridPosition);
        var startGridPosition = gridItem.StartGridPosition;
        
        for (int x = 0; x < gridItem.Width; x++)
        {
            for (int y = 0; y < gridItem.Height; y++)
            {
                if (gridItem.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(startGridPosition.x + x, startGridPosition.y + y);
                var gridCell = GetGridCell(newGridPosition);
                gridCell.GridItem = null;
            }
        }

        return gridItem;
    }
}