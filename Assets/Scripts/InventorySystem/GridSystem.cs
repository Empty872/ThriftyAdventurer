using System;
using System.Collections.Generic;
using DefaultNamespace;
using Saves;
using UnityEngine;
using Object = UnityEngine.Object;

public class GridSystem
{
    public int Height { get; private set; }
    public int Width { get; private set; }
    public float CellSize { get; private set; }
    private GridCell[,] _gridCellsArray;
    private GridSystemVisual _gridSystemVisual;
    private Transform _itemsParent;
    public bool IsActive { get; private set; }

    public float GetScaledCellSize()
    {
        return Mathf.Min(Screen.height, Screen.width) / 16.875f;
    }

    public GridSystem(int width, int height, float cellSize, GridSystemVisual gridSystemVisual, Transform itemsParent)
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
        _itemsParent = itemsParent;
    }

    public GridPosition GetGridPosition(Vector3 worldPosition)
    {
        var trueWorldPosition = worldPosition - _gridSystemVisual.PivotPosition;
        return new GridPosition(Mathf.RoundToInt(trueWorldPosition.x / GetScaledCellSize()),
            Mathf.RoundToInt(trueWorldPosition.y / GetScaledCellSize()));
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

    public void SetGridItem(GridPosition gridPosition, BaseItem item)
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

        var lastGridPosition = item.LastGridPosition;
        var lastGridSystem = item.LastGridSystem;
        item.SetLastGridData(this, gridPosition);
        item.transform.position = GetTrueWorldPosition(gridPosition) +
                                  new Vector3(item.Width - 1, item.Height - 1, 0) * GetScaledCellSize() / 2;
        item.transform.parent = _itemsParent;
        item.OnAnyItemPlacedInvoke(new BaseItem.GridItemMovedEventArgs()
        {
            FromGridPosition = lastGridPosition,
            FromGridSystem = lastGridSystem,
            ToGridPosition = item.LastGridPosition,
            ToGridSystem = item.LastGridSystem,
            ItemData = item.ItemData
        });
    }

    public bool CanPlaceGridItem(GridPosition gridPosition, BaseItem item)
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

        return canBePlaced;
    }

    public bool TryPlaceGridItem(GridPosition gridPosition, BaseItem item)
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

    public bool TryMergeGridItem(GridPosition gridPosition, BaseItem item, BaseItem placedItem)
    {
        if (!item.TryGetComponent(out EquipmentItem equipmentItem) ||
            !placedItem.TryGetComponent(out EquipmentItem placedEquipmentItem))
        {
            return false;
        }

        if (placedItem.GetStartGridPosition() == gridPosition)
        {
            return placedEquipmentItem.TryMerge(equipmentItem);
        }

        return false;
    }

    public bool TryMergeGridItem(GridPosition gridPosition, BaseItem item)
    {
        if (!item.TryGetComponent(out EquipmentItem equipmentItem))
        {
            return false;
        }

        BaseItem firstItem = null;
        for (int x = 0; x < item.Width; x++)
        {
            for (int y = 0; y < item.Height; y++)
            {
                if (item.Grid[x][y] is false) continue;
                var newGridPosition = new GridPosition(gridPosition.x + x, gridPosition.y + y);
                var gridCell = GetGridCell(newGridPosition);

                if (firstItem is null)
                {
                    firstItem = gridCell.Item;
                }

                if (gridCell.Item is null || gridCell.Item != firstItem)
                {
                    return false;
                }
            }
        }

        if (firstItem.TryGetComponent(out EquipmentItem placedEquipmentItem))
        {
            return placedEquipmentItem.TryMerge(equipmentItem);
        }

        return false;
    }

    public bool TryUseGridItem(BaseItem item)
    {
        var gridPosition = item.GetStartGridPosition();
        if (!IsValidGridPosition(gridPosition)) return false;
        var placedItem = GetGridItem(gridPosition);
        if (TryMergeGridItem(gridPosition, item))
        {
            return true;
        }

        return TryPlaceGridItem(gridPosition, item);
    }

    public BaseItem GetGridItem(GridPosition gridPosition) => GetGridCell(gridPosition).Item;

    public BaseItem TakeGridItem(GridPosition gridPosition)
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

        gridItem.transform.SetParent(_gridSystemVisual.transform.root);
        return gridItem;
    }

    public Vector3 GetTrueWorldPosition(GridPosition gridPosition)
    {
        if ((gridPosition.x >= Width || gridPosition.x < 0) && (gridPosition.y >= Height || gridPosition.y < 0))
        {
            return Vector3.zero;
        }

        return _gridSystemVisual.GridSystemVisualSingleArray[gridPosition.x, gridPosition.y].transform.position;
    }


    public bool CanPlaceItem(BaseItem item)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var gridPosition = new GridPosition(x, y);
                if (CanPlaceGridItem(gridPosition, item))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool TryPlaceItem(BaseItem item)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var gridPosition = new GridPosition(x, y);
                if (TryPlaceGridItem(gridPosition, item))
                {
                    item.gameObject.SetActive(true);
                    return true;
                }
            }
        }

        return false;
    }

    public bool TrySpawnItem(BaseItem itemPrefab)
    {
        var itemInstance = GameObject.Instantiate(itemPrefab, _itemsParent);
        return TryPlaceItem(itemInstance);
    }

    public bool TrySpawnItem(UniversalItem universalItem)
    {
        if (!CanPlaceItem(universalItem.BaseItem))
        {
            return false;
        }

        var itemInstance = ItemFactory.Instance.Create(universalItem);
        // var itemInstance = GameObject.Instantiate(itemPrefab, _itemsParent);
        return TryPlaceItem(itemInstance);
    }

    public void PlaceItem(BaseItem item)
    {
        if (!TryPlaceItem(item))
        {
            throw new Exception($"Grid item wasn't spawned");
        }
    }

    public void PlaceItems(List<BaseItem> items)
    {
        foreach (var item in items)
        {
            PlaceItem(item);
        }
    }

    public bool TryPlaceItems(List<BaseItem> items)
    {
        var allPlaced = true;
        foreach (var item in items)
        {
            allPlaced = allPlaced && TryPlaceItem(item);
        }

        return allPlaced;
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
        _gridSystemVisual.gameObject.SetActive(value);
    }

    public void MakeActive(bool value)
    {
        IsActive = value;
    }

    public void RestoreSave(InventorySave inventorySave)
    {
        foreach (var inventoryItem in inventorySave.inventoryItems)
        {
            var itemInstance = ItemFactory.Instance.Create(UniversalItem.Create(inventoryItem.universalItemSave));
            itemInstance.gameObject.SetActive(true);
            SetGridItem(inventoryItem.gridPosition, itemInstance);
        }
    }
}