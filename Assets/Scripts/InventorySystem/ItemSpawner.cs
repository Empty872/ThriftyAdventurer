using UnityEngine;

public class ItemSpawner : MonoSingleton<ItemSpawner>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform _itemPrefab;
    [SerializeField] private Transform _itemTransformParent;


    public GridItem SpawnItem(GridItemData itemData)
    {
        var item = Instantiate(_itemPrefab, _itemTransformParent).GetComponent<GridItem>();
        item.Initialise(itemData);
        return item;
    }
}