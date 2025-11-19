using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoSingleton<CameraManager>
{
    [SerializeField] private RectTransform _canvasRect;
    [SerializeField] private Group _group;
    [SerializeField] private CinemachineCamera _stageCamera;
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private Camera _mainCamera;
    public Camera MainCamera => _mainCamera;

    private void OnEnable() 
    {
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        _group.OnStageStartTriggered += Group_OnStageStartTriggered;
    }
    private void OnDisable() 
    {
        GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        _group.OnStageStartTriggered -= Group_OnStageStartTriggered;
    }

    private void Update()
    {
        var currentRect = _mainCamera.rect;
        currentRect.width = 960f/_canvasRect.rect.width;
        _mainCamera.rect = currentRect;
    }

    private void Group_OnStageStartTriggered()
    {
        SetToStage(GameController.Instance.CurrentStage);
        _playerCamera.gameObject.SetActive(false);
    }

    private void GameManager_OnStageChanged()
    {
        _playerCamera.gameObject.SetActive(true);
    }


    private void SetToStage(Stage stage)
    {
        _stageCamera.Follow = stage.PointForPlayer;
    }
}