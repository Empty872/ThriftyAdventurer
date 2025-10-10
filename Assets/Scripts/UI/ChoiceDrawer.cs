using System;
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
        private Func<ChoiceSuccessMessage> _leftChoiceFunction;
        private Func<ChoiceSuccessMessage> _rightChoiceFunction;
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
            Func<ChoiceSuccessMessage> leftChoiceFunction,
            Func<ChoiceSuccessMessage> rightChoiceFunction)
        {
            _text.text = text;
            _leftChoiceText.text = leftChoiceText;
            _rightChoiceText.text = rightChoiceText;
            _leftChoiceFunction = leftChoiceFunction;
            _rightChoiceFunction = rightChoiceFunction;
            gameObject.SetActive(true);
        }

        public void Show(string text,
            Func<ChoiceSuccessMessage> leftChoiceFunction,
            Func<ChoiceSuccessMessage> rightChoiceFunction)
        {
            Show(text, DEFAULT_LEFT_TEXT, DEFAULT_RIGHT_TEXT, leftChoiceFunction, rightChoiceFunction);
        }

        public void Show(string text,
            Func<ChoiceSuccessMessage> leftChoiceFunction)
        {
            Show(text, leftChoiceFunction, ChoiceSuccessMessage.DefaultCreate);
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

        private void MakeChoice(Func<ChoiceSuccessMessage> func)
        {
            var choiceSuccessMessage = func.Invoke();
            if (choiceSuccessMessage.IsSuccess)
            {
                Hide();
            }
            else
            {
                _message.text = choiceSuccessMessage.Message;
            }
        }
    }

    public struct ChoiceSuccessMessage
    {
        public bool IsSuccess { get; }
        public string Message { get; }

        public ChoiceSuccessMessage(bool isSuccess, string message)
        {
            IsSuccess = isSuccess;
            Message = message;
        }

        public static ChoiceSuccessMessage DefaultCreate()
        {
            return new ChoiceSuccessMessage(true, null);
        }
    }
}