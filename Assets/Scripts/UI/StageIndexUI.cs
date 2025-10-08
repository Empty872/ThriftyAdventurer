using System;
using TMPro;
using UnityEngine;

public class StageIndexUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        GameController.Instance.OnStageStarted += GameManager_OnStageStarted;
    }

    private void GameManager_OnStageStarted()
    {
        _text.text = GameController.Instance.CurrentStageIndex.ToString();
    }
}