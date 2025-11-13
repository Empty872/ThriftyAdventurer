using System;
using UnityEngine;

namespace DefaultNamespace.UI
{
    public class InterStageActivatable : MonoBehaviour
    {
        [SerializeField] private GameObject _target;

        private void OnEnable()
        {
            GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
            GameController.Instance.OnStageCompleted += GameManager_OnStageCompleted;
        }

        private void OnDisable()
        {
            GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
            GameController.Instance.OnStageCompleted -= GameManager_OnStageCompleted;
        }

        private void GameManager_OnStageChanged()
        {
            _target.SetActive(true);
        }

        private void GameManager_OnStageCompleted()
        {
            _target.SetActive(false);
        }
    }
}