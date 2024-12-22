using UnityEngine;

public class ItemFactory : MonoSingleton<ItemFactory>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform _itemPrefab;
    [SerializeField] private Transform _itemTransformParent;


    public Item Create(ItemData itemData, int level = 1)
    {
        var item = Instantiate(_itemPrefab, _itemTransformParent).GetComponent<Item>();
        item.Initialise(itemData, level);
        item.gameObject.SetActive(false);
        return item;
    }
}