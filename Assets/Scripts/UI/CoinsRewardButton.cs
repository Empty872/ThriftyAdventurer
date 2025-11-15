using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CoinsRewardButton : MonoBehaviour
{
    [SerializeField] private int _coinsCount;
    [SerializeField] private AdShower _adShower;
    private readonly string COINS_REWARD = "CoinsReward";
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(Use);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(Use);
    }

    private void Use()
    {
        _adShower.ShowRewardedAd(COINS_REWARD, () => MoneySystem.Instance.Money += _coinsCount);
        gameObject.SetActive(false);
    }
}