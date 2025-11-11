using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class Hideable : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _objects;
        [SerializeField] private Button _showButton;
        [SerializeField] private Button _hideButton;

        private void OnEnable()
        {
            _showButton.onClick.AddListener(Show);
            _hideButton.onClick.AddListener(Hide);
        }
        private void OnDisable()
        {
            _showButton.onClick.RemoveListener(Show);
            _hideButton.onClick.RemoveListener(Hide);
        }

        public void Show()
        {
            foreach (var obj in _objects)
            {
                obj.SetActive(true);
            }

            _showButton.gameObject.SetActive(false);
            _hideButton.gameObject.SetActive(true);
        }

        public void Hide()
        {
            foreach (var obj in _objects)
            {
                obj.SetActive(false);
            }

            _showButton.gameObject.SetActive(true);
            _hideButton.gameObject.SetActive(false);
        }
    }
}