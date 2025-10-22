using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ShopSlotDrawer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private ShopDrawer _shopDrawer;
        [SerializeField] private Image _itemImage;
        [SerializeField] private TextMeshProUGUI _itemName;
        [SerializeField] private TextMeshProUGUI _itemCost;
        [SerializeField] private Button _buyButton;
        private Func<SuccessMessage> _buttonFunction;
        private Product _product;
        public static event Action<ItemData, int> OnAnyHovered;

        private void OnEnable()
        {
            _buyButton.onClick.AddListener(TryBuy);
        }

        private void OnDisable()
        {
            _buyButton.onClick.RemoveListener(TryBuy);
        }

        public void SetProduct(Product product)
        {
            _product = product;
            _itemImage.sprite = product.ItemData.Image;
            _itemName.text = product.ItemData.Name;
            _itemCost.text = product.Cost.ToString();
            _buttonFunction = product.TryBuyFunction;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            MouseController.Instance.ShopItem = ImaginaryItem.Create(_product.ItemData, _product.Level);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            MouseController.Instance.ShopItem = null;
        }

        public void TryBuy()
        {
            if (_buttonFunction is null)
            {
                throw new NullReferenceException($"You have to set a function to {_buttonFunction}");
            }

            var result = _buttonFunction.Invoke();
            if (result.IsSuccess)
            {
                gameObject.SetActive(false);
            }
            else
            {
                _shopDrawer.ShowMessage(result.Message);
            }
        }
    }
}