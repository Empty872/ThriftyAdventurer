using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ShopDrawer : MonoSingleton<ShopDrawer>
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _rewardButton;
        [SerializeField] private List<ShopSlotDrawer> _shopSlotDrawers;
        public UnityEvent OnShowed;
        public UnityEvent OnHided;
        // private Action _onCloseShopAction; 


        private void Start()
        {
            CloseShop();
        }

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(Hide);
            _openButton.onClick.AddListener(Show);
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(Hide);
            _openButton.onClick.RemoveListener(Show);
        }

        public void Show()
        {
            _content.SetActive(true);
            OnShowed?.Invoke();
        }

        public void Hide()
        {
            _content.SetActive(false);
            OnHided?.Invoke();
        }

        public void OpenShop()
        {
            Show();
            _openButton.gameObject.SetActive(true);
            _rewardButton.gameObject.SetActive(true);
            GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        }

        public void CloseShop()
        {
            Hide();
            _openButton.gameObject.SetActive(false);
        }


        public void Init(List<Product> goods)
        {
            // _onCloseShopAction = onCloseShopButton;
            for (int i = 0; i < goods.Count; i++)
            {
                _shopSlotDrawers[i].SetProduct(goods[i]);
                _shopSlotDrawers[i].Show();
            }
        }

        private void GameManager_OnStageChanged()
        {
            CloseShop();
            GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        }

        public void ShowMessage(string message)
        {
            _message.text = message;
            _message.gameObject.SetActive(true);
            _message.DOKill();
            _message.alpha = 1;
            _message.DOFade(0, 5);
        }
    }
}