using UnityEngine;

public class ItemSpawner : MonoSingleton<ItemSpawner>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform _itemPrefab;
    [SerializeField] private Transform _itemTransformParent;


    public Item SpawnItem(ItemData itemData)
    {
        var item = Instantiate(_itemPrefab, _itemTransformParent).GetComponent<Item>();
        item.Initialise(itemData);
        return item;
    }
}