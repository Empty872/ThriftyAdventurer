using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ChoiceDrawer : MonoSingleton<ChoiceDrawer>
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TextMeshProUGUI _leftChoiceText;
        [SerializeField] private TextMeshProUGUI _rightChoiceText;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button _leftChoiceButton;
        [SerializeField] private Button _rightChoiceButton;
        [SerializeField] private Button _rewardButton;
        private Func<SuccessMessage> _leftChoiceFunction;
        private Func<SuccessMessage> _rightChoiceFunction;
        private const string DEFAULT_LEFT_TEXT = "Принять";
        private const string DEFAULT_RIGHT_TEXT = "Отказаться";

        private void Start()
        {
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _leftChoiceButton.onClick.AddListener(MakeLeftChoice);
            _rightChoiceButton.onClick.AddListener(MakeRightChoice);
        }

        private void OnDisable()
        {
            _leftChoiceButton.onClick.RemoveListener(MakeLeftChoice);
            _rightChoiceButton.onClick.RemoveListener(MakeRightChoice);
        }

        public void Show(string text, string leftChoiceText, string rightChoiceText,
            Func<SuccessMessage> leftChoiceFunction,
            Func<SuccessMessage> rightChoiceFunction,
            bool showAdRewardButton = true)
        {
            _text.text = text;
            _leftChoiceText.text = leftChoiceText;
            _rightChoiceText.text = rightChoiceText;
            _leftChoiceFunction = leftChoiceFunction;
            _rightChoiceFunction = rightChoiceFunction;
            gameObject.SetActive(true);
            if (showAdRewardButton)
            {
                _rewardButton.gameObject.SetActive(true);
            }
        }

        public void Show(string text,
            Func<SuccessMessage> leftChoiceFunction,
            Func<SuccessMessage> rightChoiceFunction,
            bool showAdRewardButton = true)
        {
            Show(text, DEFAULT_LEFT_TEXT, DEFAULT_RIGHT_TEXT, leftChoiceFunction, rightChoiceFunction,
                showAdRewardButton);
        }

        public void Show(string text,
            Func<SuccessMessage> leftChoiceFunction,
            bool showAdRewardButton = true)
        {
            Show(text, leftChoiceFunction, SuccessMessage.SuccessCreate, showAdRewardButton);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void MakeLeftChoice()
        {
            MakeChoice(_leftChoiceFunction);
        }

        public void MakeRightChoice()
        {
            MakeChoice(_rightChoiceFunction);
        }

        private void MakeChoice(Func<SuccessMessage> func)
        {
            var choiceSuccessMessage = func.Invoke();
            if (choiceSuccessMessage.IsSuccess)
            {
                Hide();
            }
            else
            {
                _message.text = choiceSuccessMessage.Message;
                _message.gameObject.SetActive(true);
                _message.DOKill();
                _message.alpha = 1;
                _message.DOFade(0, 5);
            }
        }
    }
}

public struct SuccessMessage
{
    public bool IsSuccess { get; }
    public string Message { get; }

    public SuccessMessage(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public static SuccessMessage SuccessCreate()
    {
        return new SuccessMessage(true, null);
    }

    public static SuccessMessage Create(bool isSuccess, string message)
    {
        return new SuccessMessage(isSuccess, message);
    }

    public static SuccessMessage NotEnoughMoneyCreate()
    {
        return new SuccessMessage(false, "Недостаточно денег");
    }
}