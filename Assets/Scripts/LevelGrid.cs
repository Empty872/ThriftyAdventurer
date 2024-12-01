using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class LevelGrid : MonoSingleton<LevelGrid>
{
    private GridSystem _gridSystem;
    public GridSystem GridSystem => _gridSystem;
    private int _width = 7;
    private int _height = 7;
    private float _cellSize = 64f;
    public int Height => _gridSystem.Height;
    public int Width => _gridSystem.Width;
    public float CellSize => _gridSystem.CellSize;
    public GridItem gridItem1;
    public GridItem gridItem2;
    public GridItem gridItem3;


    private void Awake()
    {
        _gridSystem = new GridSystem(_width, _height, _cellSize);
    }

    private void Start()
    {
        SetGridItem(new GridPosition(0, 0), gridItem1);
        SetGridItem(new GridPosition(2, 2), gridItem2);
        SetGridItem(new GridPosition(4, 4), gridItem3);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) => _gridSystem.GetGridPosition(worldPosition);

    public Vector3 GetTrueWorldPosition(GridPosition gridPosition) =>
        GridSystemVisual.Instance.Center + _gridSystem.GetWorldPosition(gridPosition);

    public GridCell GetGridCell(GridPosition gridPosition) => _gridSystem.GetGridCell(gridPosition);

    public bool IsValidGridPosition(GridPosition gridPosition) => _gridSystem.IsValidGridPosition(gridPosition);

    public void SetGridItem(GridPosition gridPosition, GridItem gridItem) =>
        _gridSystem.SetGridItem(gridPosition, gridItem);

    // public bool TryPlaceGridItem(Vector2 mousePosition, GridItem gridItem) => _gridSystem.TryPlaceGridItem(mousePosition, gridItem);
    public bool TryPlaceGridItem(GridItem gridItem) => _gridSystem.TryPlaceGridItem(gridItem);

    public GridItem GetGridItem(GridPosition gridPosition) => _gridSystem.GetGridItem(gridPosition);
    public bool TryUseGridItem(GridItem gridItem) => _gridSystem.TryUseGridItem(gridItem);

    public GridItem TakeGridItem(GridPosition gridPosition) => _gridSystem.TakeGridItem(gridPosition);
}