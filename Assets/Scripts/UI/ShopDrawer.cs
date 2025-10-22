using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ShopDrawer : MonoSingleton<ShopDrawer>
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button closeButton;
        [SerializeField] private List<ShopSlotDrawer> _shopSlotDrawers;
        private Action _onCloseShopAction;


        private void Start()
        {
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            closeButton.onClick.AddListener(CloseShop);
        }

        private void OnDisable()
        {
            closeButton.onClick.RemoveListener(CloseShop);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }


        public void CloseShop()
        {
            Hide();
            _onCloseShopAction?.Invoke();
        }


        public void Init(List<Product> goods, Action onCloseShopButton)
        {
            _onCloseShopAction = onCloseShopButton;
            for (int i = 0; i < goods.Count; i++)
            {
                _shopSlotDrawers[i].SetProduct(goods[i]);
                _shopSlotDrawers[i].gameObject.SetActive(true);
            }
        }

        public void ShowMessage(string message)
        {
            _message.text = message;
            _message.gameObject.SetActive(true);
        }
    }
}