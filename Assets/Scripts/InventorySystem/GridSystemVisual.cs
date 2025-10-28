using UnityEngine;

public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] private Transform _gridSystemVisualSinglePrefab;
    [SerializeField] private Transform _gridCellParent;
    private GridSystemVisualSingle[,] _gridSystemVisualSingleArray;
    private GridSystem _gridSystem;
    public Transform GridCellParent => _gridCellParent;
    public Vector3 Center => _gridCellParent.position;
    public Vector3 PivotPosition => Center -
                                    new Vector3((float)(_gridSystem.Width - 1) / 2,
                                        (float)(_gridSystem.Height - 1) / 2,
                                        0) * LevelGrid.Instance.CellSize;

    private void OnEnable()
    {
        BaseItem.AnyGridItemMoved += GridItemOnAnyGridItemMoved;
        BaseItem.AnyGridItemPlaced += GridItemOnAnyGridItemPlaced;
    }

    private void GridItemOnAnyGridItemMoved(object sender, BaseItem.GridItemMovedEventArgs e)
    {
        if (e.fromGridSystem == _gridSystem) ColorFree(e.fromGridPosition, e.itemData);
        if (e.toGridSystem == _gridSystem) ColorPossibility(e.toGridPosition, e.itemData);
    }

    private void GridItemOnAnyGridItemPlaced(object sender, BaseItem.GridItemMovedEventArgs e)
    {
        if (e.fromGridSystem == _gridSystem) ColorFree(e.fromGridPosition, e.itemData);
        if (e.toGridSystem == _gridSystem) ColorOccupied(e.toGridPosition, e.itemData);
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
                    var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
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
                var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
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
                    var grid = _gridSystemVisualSingleArray[gridPosition.x + x, gridPosition.y + y];
                    if (_gridSystem.GetGridCell(newGridPosition).Item != null)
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

    public void Visualise(GridSystem gridSystem)
    {
        _gridSystem = gridSystem;
        _gridSystemVisualSingleArray = new GridSystemVisualSingle[_gridSystem.Width, _gridSystem.Height];
        for (var x = 0; x < _gridSystem.Width; x++)
        {
            for (var y = 0; y < _gridSystem.Height; y++)
            {
                var gridPosition = new GridPosition(x, y);
                _gridSystemVisualSingleArray[x, y] = Instantiate(_gridSystemVisualSinglePrefab,
                    _gridSystem.GetTrueWorldPosition(gridPosition),
                    Quaternion.identity).GetComponent<GridSystemVisualSingle>();
                _gridSystemVisualSingleArray[x, y].transform.SetParent(_gridCellParent);
            }
        }
    }
}