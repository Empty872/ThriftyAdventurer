using System;
using TMPro;
using UnityEngine;

public class StageIndexUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageStarted;
    }
    private void OnDisable()
    {
        GameController.Instance.OnStageChanged -= GameManager_OnStageStarted;
    }

    private void GameManager_OnStageStarted()
    {
        _text.text = GameController.Instance.CurrentStageIndex.ToString();
    }
}