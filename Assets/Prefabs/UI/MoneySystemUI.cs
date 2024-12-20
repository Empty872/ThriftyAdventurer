using System;
using TMPro;
using UnityEngine;

public class MoneySystemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        MoneySystem.Instance.OnMoneyChanged += MoneySystem_OnMoneyChanged;
    }

    private void MoneySystem_OnMoneyChanged()
    {
        _text.text = MoneySystem.Instance.Money.ToString();
    }
}