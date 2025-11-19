using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;
using UnityEngine.Serialization;

public class LevelGrid : MonoSingleton<LevelGrid>
{
    public GridSystem InventoryGridSystem { get; private set; }
    public GridSystem LocationInventoryGridSystem { get; private set; }
    public Hideable LocationInventoryHideable { get; private set; }
    [SerializeField] private List<UniversalItem> _startItems;
    [SerializeField] private SerializedDictionary<UniversalItem, float> _startWeapons;
    [SerializeField] private SerializedDictionary<UniversalItem, float> _startArmors;
    [SerializeField] private SerializedDictionary<UniversalItem, float> _startHelmets;
    [SerializeField] private SerializedDictionary<UniversalItem, float> _startBoots;
    [SerializeField] private GridSystemVisual _inventoryGridSystemVisual;
    [SerializeField] private GridSystemVisual _temporaryGridSystemVisual;
    [SerializeField] private Transform _inventoryItemsParent;
    [SerializeField] private Transform _locationItemsParent;
    private int _InventoryWidth = 7;
    private int _InventoryHeight = 7;
    private int _locationInventoryHeight = 7;
    private int _locationInventoryWidth = 14;
    private float _cellSize = 64f;
    public float CellSize => _cellSize;
    [SerializeField] private EquipmentSlotCell _helmetGridCell;
    [SerializeField] private EquipmentSlotCell _armorGridCell;
    [SerializeField] private EquipmentSlotCell _mainWeaponGridCell;
    [SerializeField] private EquipmentSlotCell _secondaryWeaponGridCell;
    [SerializeField] private EquipmentSlotCell _pantsGridCell;
    [SerializeField] private EquipmentSlotCell _firstAccessoryGridCell;
    [SerializeField] private EquipmentSlotCell _secondAccessoryGridCell;
    [SerializeField] private ConsumableGridCell _consumableGridCell;
    public SpecialGridCell MainWeaponGridCell => _mainWeaponGridCell;

    public static float GetScaledCellSize()
    {
        return Mathf.Min(Screen.height, Screen.width) / 16.875f;
    }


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


    protected override void Awake()
    {
        base.Awake();
        // SetCellSize();
        InventoryGridSystem = new GridSystem(_InventoryWidth, _InventoryHeight, _cellSize, _inventoryGridSystemVisual,
            _inventoryItemsParent);
        LocationInventoryGridSystem =
            new GridSystem(_locationInventoryWidth, _locationInventoryHeight, _cellSize, _temporaryGridSystemVisual,
                _locationItemsParent);
        LocationInventoryHideable = _temporaryGridSystemVisual.GetComponent<Hideable>();
        // _inventoryGridSystemVisual.Visualise(InventoryGridSystem);
        // _temporaryGridSystemVisual.Visualise(LocationInventoryGridSystem);
    }

    // private void SetCellSize()
    // {
    //     var width = Screen.width;
    //     var height = Screen.height;
    //     var modifier = 16.875f;
    //     _cellSize = Mathf.Min(width, height) / modifier;
    // }

    private void Start()
    {
        // InventoryGridSystem = new GridSystem(_InventoryWidth, _InventoryHeight, _cellSize, _inventoryGridSystemVisual,
        //     _inventoryItemsParent);
        // LocationInventoryGridSystem =
        //     new GridSystem(_locationInventoryWidth, _locationInventoryHeight, _cellSize, _temporaryGridSystemVisual,
        //         _locationItemsParent);
        // LocationInventoryHideable = _temporaryGridSystemVisual.GetComponent<Hideable>();
        _inventoryGridSystemVisual.Visualise(InventoryGridSystem);
        _temporaryGridSystemVisual.Visualise(LocationInventoryGridSystem);
        StartCoroutine(StartSecondFrame());
    }

    private IEnumerator StartSecondFrame()
    {
        yield return null;

        foreach (var item in _startItems)
        {
            LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(item));
        }

        LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(_startWeapons.GetRandomElement()));
        LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(_startHelmets.GetRandomElement()));
        LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(_startArmors.GetRandomElement()));
        LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(_startBoots.GetRandomElement()));
        // _startWeapons.GetRandomElement();
        // foreach (var item in )
        // {
        //     LocationInventoryGridSystem.PlaceItem(ItemFactory.Instance.Create(item));
        // }

        // InventoryGridSystem.PlaceItem(
        //     ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem()).GetComponent<BaseItem>());
        // InventoryGridSystem.PlaceItem(
        //     ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(2), 2).GetComponent<BaseItem>());
        // InventoryGridSystem.PlaceItem(
        //     ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(3), 3).GetComponent<BaseItem>());
        // InventoryGridSystem.PlaceItem(
        //     ItemFactory.Instance.Create(DataHolder.Instance.GetRandomEquipmentItem(4), 4).GetComponent<BaseItem>());
    }

    private void OnEnable()
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted += GameManager_OnStageCompleted;
    }

    private void OnDisable()
    {
        GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted -= GameManager_OnStageCompleted;
    }

    private void GameManager_OnStageChanged()
    {
        DeactivateLocationInventory();
    }

    private void GameManager_OnStageCompleted()
    {
        ActivateLocationInventory();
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
        if (LocationInventoryGridSystem.IsActive &&
            LocationInventoryGridSystem.IsValidGridPosition(LocationInventoryGridSystem.GetGridPosition(worldPosition)))
            return LocationInventoryGridSystem;
        return null;
    }

    private void DeactivateLocationInventory()
    {
        LocationInventoryGridSystem.SetActive(false);
        // LocationInventoryGridSystem.IsActive = false;
        // _temporaryGridSystemVisual.GridCellParent.gameObject.SetActive(false);
        LocationInventoryGridSystem.Clear();
    }

    public void ActivateLocationInventory()
    {
        LocationInventoryGridSystem.SetActive(true);
        LocationInventoryHideable.Show();
        // var item = LocationInventoryGridSystem.GetGridItem(new GridPosition(0, 0));
        // Debug.Log(item.ItemData.Name);
        // foreach (var cell in item.Cells)
        // {
        //     Debug.Log(cell.localPosition);
        // }
        // _temporaryGridSystemVisual.GridCellParent.gameObject.SetActive(true);
    }

    public void TryPlaceItemInPlayerInventory(BaseItem item)
    {
        if (!InventoryGridSystem.TryPlaceItem(item))
        {
            LocationInventoryGridSystem.PlaceItem(item);
        }
    }

    public void TryPlaceLocationItemsInInventory()
    {
        for (int y = 0; y < LocationInventoryGridSystem.Height; y++)
        {
            for (int x = 0; x < LocationInventoryGridSystem.Width; x++)
            {
                var gridPosition = new GridPosition(x, y);
                var item = LocationInventoryGridSystem.GetGridItem(gridPosition);
                if (item is null)
                {
                    continue;
                }

                var takenItem = LocationInventoryGridSystem.TakeGridItem(gridPosition);
                if (!InventoryGridSystem.TryPlaceItem(takenItem))
                {
                    LocationInventoryGridSystem.PlaceItem(takenItem);
                }
            }
        }
    }

    public void MakeLocationInventoryActive(bool value)
    {
        LocationInventoryGridSystem.MakeActive(value);
    }
}