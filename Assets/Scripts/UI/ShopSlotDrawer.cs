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
        [SerializeField] private GameObject _holder;
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Image _itemImage;
        [SerializeField] private TextMeshProUGUI _itemName;
        [SerializeField] private TextMeshProUGUI _itemCost;
        [SerializeField] private Button _buyButton;
        private Func<SuccessMessage> _buttonFunction;
        private Product _product;
        public static event Action<BaseItemData, int> OnAnyHovered;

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
            _itemImage.sprite = product.UniversalItem.BaseItem.ItemData.Image;
            _backgroundImage.color = DataHolder.Instance.GetGridItemColor(product.UniversalItem.Level);
            _itemName.text = product.UniversalItem.BaseItem.ItemData.Name;
            _itemCost.text = product.UniversalItem.Cost.ToString();
            _buttonFunction = product.TryBuyFunction;
        }

        public void Show()
        {
            _holder.SetActive(true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_product.UniversalItem.BaseItem.TryGetComponent(out EquipmentItem equipmentItem))
            {
                return;
            }

            MouseController.Instance.ShopItem =
                ImaginaryItem.Create(equipmentItem, _product.UniversalItem.Level);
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
                _holder.SetActive(false);
            }
            else
            {
                _shopDrawer.ShowMessage(result.Message);
            }
        }
    }
}