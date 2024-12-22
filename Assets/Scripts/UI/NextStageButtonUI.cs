using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class NextStageButtonUI : MonoBehaviour
{
    public Button Button { get; private set; }

    private void Awake()
    {
        Button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        Button.onClick.AddListener(() => Debug.Log("Clicked"));
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameManager.Instance.OnStageCompleted += GameManager_OnStageCompleted;
    }

    private void GameManager_OnStageChanged()
    {
        gameObject.SetActive(false);
    }

    private void GameManager_OnStageCompleted()
    {
        Debug.Log("StaeCOmpleted");
        gameObject.SetActive(true);
    }
}