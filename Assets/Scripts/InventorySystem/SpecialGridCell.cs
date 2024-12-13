using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;

public class SpecialGridCell : MonoBehaviour
{
    // public float CellHeight { get; private set; }
    // public float CellWidth { get; private set; }
    [SerializeField] private EquipmentType _equipmentType;
    [SerializeField] private Image _gridCell;
    [SerializeField] private Image _itemImage;
    public float CellHeight { get; private set; }
    public float CellWidth { get; private set; }

    public GridItem GridItem { get; private set; }

    // public SpecialGridCell(int height, int width)
    // {
    //     CellHeight = height;
    //     CellWidth = width;
    // }
    public Vector2 StartPoint => (Vector2)transform.position - new Vector2(CellWidth, CellHeight) / 2;
    public Vector2 EndPoint => (Vector2)transform.position + new Vector2(CellWidth, CellHeight) / 2;

    private void Start()
    {
        CellWidth = _gridCell.GetComponent<RectTransform>().sizeDelta.x;
        CellHeight = _gridCell.GetComponent<RectTransform>().sizeDelta.y;
        // _gridCell.GetComponent<RectTransform>().sizeDelta = new Vector2(CellWidth, CellHeight);
        // _itemImage.GetComponent<RectTransform>().sizeDelta = new Vector2(CellWidth, CellHeight);
    }

    // public bool TryUseGridItem(GridItem gridItem)
    // {
    //     if (GridItem is null)
    //     {
    //         TryPlaceGridItem(gridItem);
    //     }
    //     else
    //     {
    //         if (!TryMergeGridItem(gridItem, GridItem))
    //         {
    //             ChangeGridItem()
    //         }
    //     }
    //     return GridItem is null
    //         ? TryPlaceGridItem(gridItem)
    //         : TryMergeGridItem(gridItem, GridItem);
    // }
    public GridItem TryUseGridItem(GridItem gridItem)
    {
        if (GridItem is null)
        {
            if (!TryPlaceGridItem(gridItem)) return gridItem;
        }
        else
        {
            if (!TryMergeGridItem(gridItem, GridItem))
            {
                return ChangeGridItem(gridItem);
            }
        }

        return null;
    }

    public bool TryPlaceGridItem(GridItem gridItem)
    {
        if (gridItem.GridItemData.Type != _equipmentType) return false;
        GridItem = gridItem;
        gridItem.gameObject.SetActive(false);
        UpdateVisual();

        return true;
    }

    public bool TryMergeGridItem(GridItem gridItem, GridItem placedGridItem)
    {
        var result = placedGridItem.TryMerge(gridItem);
        UpdateVisual();
        return result;
    }

    public GridItem ChangeGridItem(GridItem gridItem)
    {
        var placedGridItem = GridItem;
        GridItem = gridItem;
        GridItem.gameObject.SetActive(false);
        placedGridItem.gameObject.SetActive(true);
        UpdateVisual();
        return placedGridItem;
    }

    public GridItem TakeGridItem()
    {
        if (GridItem is null) return null;
        var gridItem = GridItem;
        GridItem = null;
        gridItem.gameObject.SetActive(true);
        UpdateVisual();
        return gridItem;
    }

    public void UpdateVisual()
    {
        if (GridItem is null)
        {
            _itemImage.enabled = false;
            _gridCell.color = DataHolder.Instance.GetGridColor(GridCellState.Free);
        }
        else
        {
            _itemImage.enabled = true;
            _itemImage.sprite = GridItem.Image.sprite;
            _gridCell.color = DataHolder.Instance.GetGridItemColor(GridItem.Level);
        }
    }
}