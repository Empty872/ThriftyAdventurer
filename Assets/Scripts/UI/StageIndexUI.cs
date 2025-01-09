using System;
using TMPro;
using UnityEngine;

public class StageIndexUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
    }

    private void GameManager_OnStageStarted()
    {
        _text.text = GameManager.Instance.CurrentStageIndex.ToString();
    }
}