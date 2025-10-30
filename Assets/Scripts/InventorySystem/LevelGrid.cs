using System.Collections.Generic;
using UnityEngine;

public class LevelGrid : MonoSingleton<LevelGrid>
{
    public GridSystem InventoryGridSystem { get; private set; }
    public GridSystem TemporaryGridSystem { get; private set; }
    [SerializeField] private List<EquipmentItem> _startItems;
    [SerializeField] private List<BaseItem> _startBaseItems;
    [SerializeField] private GridSystemVisual _inventoryGridSystemVisual;
    [SerializeField] private GridSystemVisual _temporaryGridSystemVisual;
    public GridSystemVisual InventoryGridSystemVisual => _inventoryGridSystemVisual;
    public GridSystemVisual TemporaryGridSystemVisual => _temporaryGridSystemVisual;
    private int _igsWidth = 7;
    private int _igsHeight = 7;
    private float _cellSize = 64f;
    // public int IgsHeight => InventoryGridSystem.Height;
    // public int IgsWidth => InventoryGridSystem.Width;
    public float CellSize => _cellSize;
    // [SerializeField] private List<SpecialGridCell> _specialGridCells;
    [SerializeField] private EquipmentSlotCell _helmetGridCell;
    [SerializeField] private EquipmentSlotCell _armorGridCell;
    [SerializeField] private EquipmentSlotCell _mainWeaponGridCell;
    [SerializeField] private EquipmentSlotCell _secondaryWeaponGridCell;
    [SerializeField] private EquipmentSlotCell _pantsGridCell;
    [SerializeField] private EquipmentSlotCell _firstAccessoryGridCell;
    [SerializeField] private EquipmentSlotCell _secondAccessoryGridCell;
    [SerializeField] private ConsumableGridCell _consumableGridCell;
    public SpecialGridCell MainWeaponGridCell => _mainWeaponGridCell;

    // public List<SpecialGridCell> SpecialGridCells => _specialGridCells;
    public List<SpecialGridCell> SpecialGridCells => new()
    {
        _helmetGridCell, _armorGridCell, _mainWeaponGridCell, _secondaryWeaponGridCell, _pantsGridCell,
        _firstAccessoryGridCell, _secondAccessoryGridCell, _consumableGridCell
    };
    public List<EquipmentSlotCell> EquipmentSlotCells => new()
    {
        _helmetGridCell, _armorGridCell, _mainWeaponGridCell, _secondaryWeaponGridCell, _pantsGridCell,
        _firstAccessoryGridCell, _secondAccessoryGridCell
    };
    // public GridItem gridItem1;
    // public GridItem gridItem2;
    // public GridItem gridItem3;


    private void Awake()
    {
        InventoryGridSystem = new GridSystem(_igsWidth, _igsHeight, _cellSize, _inventoryGridSystemVisual);
        TemporaryGridSystem = new GridSystem(4, _igsHeight, _cellSize, _temporaryGridSystemVisual);
        _inventoryGridSystemVisual.Visualise(InventoryGridSystem);
        _temporaryGridSystemVisual.Visualise(TemporaryGridSystem);
    }

    private void Start()
    {
        foreach (var item in _startItems)
        {
            InventoryGridSystem.SpawnGridItem(ItemFactory.Instance.Create(item, 5).BaseItem);
        }
        foreach (var item in _startBaseItems)
        {
            InventoryGridSystem.SpawnGridItem(ItemFactory.Instance.Create(item));
        }
        InventoryGridSystem.SpawnGridItem(
            ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem().GetComponent<BaseItem>()));
        InventoryGridSystem.SpawnGridItem(
            ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(2), 2).GetComponent<BaseItem>());
        InventoryGridSystem.SpawnGridItem(
            ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(3), 3).GetComponent<BaseItem>());
        InventoryGridSystem.SpawnGridItem(
            ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(4), 4).GetComponent<BaseItem>());
    }

    private void OnEnable()
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted += GameManager_OnStageCompleted;
    }

    private void GameManager_OnStageChanged()
    {
        DisableTemporaryGridSystem();
    }

    private void GameManager_OnStageCompleted()
    {
        EnableTemporaryGridSystem();
    }

    // public Item TryTakeGridItemFromSpecialCell(SpecialGridCell specialGridCell) => specialGridCell.TakeGridItem();

    public SpecialGridCell GetSpecialGridCell(Vector2 worldPosition)
    {
        foreach (var specialGridCell in SpecialGridCells)
        {
            if (worldPosition.x > specialGridCell.StartPoint.x && worldPosition.y > specialGridCell.StartPoint.y &&
                worldPosition.x < specialGridCell.EndPoint.x && worldPosition.y < specialGridCell.EndPoint.y)
            {
                return specialGridCell;
            }
        }

        return null;
    }
    public EquipmentSlotCell GetEquipmentSlotCell(Vector2 worldPosition)
    {
        foreach (var specialGridCell in EquipmentSlotCells)
        {
            if (worldPosition.x > specialGridCell.StartPoint.x && worldPosition.y > specialGridCell.StartPoint.y &&
                worldPosition.x < specialGridCell.EndPoint.x && worldPosition.y < specialGridCell.EndPoint.y)
            {
                return specialGridCell;
            }
        }

        return null;
    }

    // public bool TryPlaceGridItem(GridPosition gridPosition, GridItem gridItem) =>
    //     InventoryGridSystem.TryPlaceGridItem(gridPosition, gridItem);

    public GridSystem GetGridSystem(Vector3 worldPosition)
    {
        if (InventoryGridSystem.IsValidGridPosition(InventoryGridSystem.GetGridPosition(worldPosition)))
            return InventoryGridSystem;
        if (TemporaryGridSystem.IsActive &&
            TemporaryGridSystem.IsValidGridPosition(TemporaryGridSystem.GetGridPosition(worldPosition)))
            return TemporaryGridSystem;
        return null;
    }

    private void DisableTemporaryGridSystem()
    {
        TemporaryGridSystem.SetActive(false);
        _temporaryGridSystemVisual.GridCellParent.gameObject.SetActive(false);
        TemporaryGridSystem.Clear();
    }

    public void EnableTemporaryGridSystem()
    {
        TemporaryGridSystem.SetActive(true);
        _temporaryGridSystemVisual.GridCellParent.gameObject.SetActive(true);
    }

    public void TrySpawnGridItemInPlayerInventory(BaseItem item)
    {
        if (!InventoryGridSystem.TrySpawnGridItem(item))
        {
            TemporaryGridSystem.SpawnGridItem(item);
        }
    }
}