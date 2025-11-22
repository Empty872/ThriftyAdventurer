using System;
using TMPro;
using UnityEngine;
using YG;

namespace DefaultNamespace.UI
{
    public class GameOverDrawer : MonoBehaviour
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private TextMeshProUGUI _text;

        private void Start()
        {
            _content.SetActive(false);
        }

        private void OnEnable()
        {
            GameController.Instance.OnGameOver += GameController_OnGameOver;
        }

        private void OnDisable()
        {
            GameController.Instance.OnGameOver -= GameController_OnGameOver;
        }

        private void GameController_OnGameOver()
        {
            _text.text =
                $"Вы потерпели поражение\nДостигнутый уровень: {GameController.Instance.CurrentStageIndex}\nВаш личный рекорд: {YG2.saves.maxStageCount}";
            _content.SetActive(true);
        }
    }
}