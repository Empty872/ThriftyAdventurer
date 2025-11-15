using System;
using System.Collections.Generic;
using UnityEngine;
using YG;

public class AdShower : MonoBehaviour
{
    [SerializeField] private bool _showAtStart;
    // private static readonly string COINS_REWARD_50_ID = "CoinsReward50Id";
    // private static readonly Dictionary<string, Action> REWARDS_DICTIONARY = new()
    // {
    //     { COINS_REWARD_50_ID, () => MoneySystem.Instance.Money += 50 }
    // };

    void Start()
    {
        if (_showAtStart)
        {
            ShowAd();
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ShowAd()
    {
        YG2.InterstitialAdvShow();
    }

    // public void ShowRewardedAd(string rewardId)
    // {
    //     if (!REWARDS_DICTIONARY.TryGetValue(rewardId, out var action))
    //     {
    //         throw new Exception($"There is no {rewardId} in {nameof(REWARDS_DICTIONARY)}");
    //     }
    //
    //     YG2.RewardedAdvShow(rewardId, action);
    // }
    public void ShowRewardedAd(string rewardId, Action action)
    {
        // if (!REWARDS_DICTIONARY.TryGetValue(rewardId, out var action))
        // {
        //     throw new Exception($"There is no {rewardId} in {nameof(REWARDS_DICTIONARY)}");
        // }

        YG2.RewardedAdvShow(rewardId, action);
    }
}