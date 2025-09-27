using System;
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

    public Item Item { get; private set; }
    public event Action OnItemUpdated;
    public static event Action OnAnyItemUpdated;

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
        _itemImage.preserveAspect = true;
    }

    public Item TryUseGridItem(Item item)
    {
        if (Item is null)
        {
            if (!TryPlaceGridItem(item)) return item;
        }
        else
        {
            if (!TryMergeGridItem(item, Item))
            {
                return ChangeGridItem(item);
            }
        }

        return null;
    }

    private bool TryPlaceGridItem(Item item)
    {
        if (item.ItemData.EquipmentType != _equipmentType) return false;
        Item = item;
        item.gameObject.SetActive(false);
        UpdateItem();
        return true;
    }

    private bool TryMergeGridItem(Item item, Item placedItem)
    {
        var result = placedItem.TryMerge(item);
        UpdateItem();
        return result;
    }

    private Item ChangeGridItem(Item item)
    {
        var placedGridItem = Item;
        Item = item;
        Item.gameObject.SetActive(false);
        placedGridItem.gameObject.SetActive(true);
        // _itemImage.rectTransform.rect.
        UpdateItem();
        return placedGridItem;
    }

    public Item TakeGridItem()
    {
        if (Item is null) return null;
        var gridItem = Item;
        Item = null;
        gridItem.gameObject.SetActive(true);
        UpdateItem();
        return gridItem;
    }

    private void UpdateVisual()
    {
        if (Item is null)
        {
            _itemImage.enabled = false;
            _gridCell.color = DataHolder.Instance.GetGridColor(GridCellState.Free);
        }
        else
        {
            _itemImage.enabled = true;
            _itemImage.sprite = Item.Image.sprite;
            _gridCell.color = DataHolder.Instance.GetGridItemColor(Item.Level);
        }
    }

    private void UpdateItem()
    {
        UpdateVisual();
        OnItemUpdated?.Invoke();
        OnAnyItemUpdated?.Invoke();
    }
}