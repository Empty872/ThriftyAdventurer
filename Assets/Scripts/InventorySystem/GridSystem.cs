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

    public void SetGridItem(GridPosition gridPosition, Item item)
    {
        for (int x = 0; x < item.Width; x++)
        {
            for (int y = 0; y < item.Height; y++)
            {
                if (item.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                var gridCell = GetGridCell(newGridPosition);
                gridCell.SetGridItem(item);
            }
        }

        item.SetLastGridPosition(this, gridPosition);
        item.transform.position = GetTrueWorldPosition(gridPosition) +
                                  new Vector3(item.Width - 1, item.Height - 1, 0) * CellSize / 2;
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

    public bool TryPlaceGridItem(GridPosition gridPosition, Item item)
    {
        var canBePlaced = true;
        for (int x = 0; x < item.Width; x++)
        {
            for (int y = 0; y < item.Height; y++)
            {
                if (item.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                if (!IsValidGridPosition(newGridPosition) ||
                    GetGridCell(newGridPosition).Item != null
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
            SetGridItem(gridPosition, item);
        }

        return canBePlaced;
    }

    public bool TryMergeGridItem(GridPosition gridPosition, Item item, Item placedItem)
    {
        if (placedItem.GetStartGridPosition() == gridPosition)
        {
            return placedItem.TryMerge(item);
        }

        return false;
    }

    public bool TryUseGridItem(Item item)
    {
        var gridPosition = item.GetStartGridPosition();
        if (!IsValidGridPosition(gridPosition)) return false;
        var placedItem = GetGridItem(gridPosition);
        return placedItem is null
            ? TryPlaceGridItem(gridPosition, item)
            : TryMergeGridItem(gridPosition, item, placedItem);
    }

    public Item GetGridItem(GridPosition gridPosition) => GetGridCell(gridPosition).Item;

    public Item TakeGridItem(GridPosition gridPosition)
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

    public void SpawnGridItem(Item item)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var gridPosition = new GridPosition(x, y);
                if (TryPlaceGridItem(gridPosition, item))
                {
                    item.gameObject.SetActive(true);
                    return;
                };
            }
        }

        throw new Exception($"Grid item wasn't spawned");
    }

    public void SpawnGridItems(List<Item> items)
    {
        foreach (var item in items)
        {
            SpawnGridItem(item);
        }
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