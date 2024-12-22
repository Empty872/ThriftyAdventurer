using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _stageCamera;
    [SerializeField] private CinemachineCamera _playerCamera;

    private void OnEnable()
    {
        GameManager.Instance.OnStageChanged += GameManager_OnStageChanged;
        // GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
        GameManager.Instance.Player.OnStageStartTriggered += Player_OnStageStartTriggered;
    }

    private void Player_OnStageStartTriggered()
    {
        SetToStage(GameManager.Instance.CurrentStage);
        _playerCamera.gameObject.SetActive(false);
    }

    // private void GameManager_OnStageStarted()
    // {
    //     _playerCamera.gameObject.SetActive(false);
    // }

    private void GameManager_OnStageChanged()
    {
        _playerCamera.gameObject.SetActive(true);
        // SetToStage(GameManager.Instance.CurrentStage);
    }


    private void SetToStage(Stage stage)
    {
        _stageCamera.Follow = stage.PointForPlayer;
    }
}