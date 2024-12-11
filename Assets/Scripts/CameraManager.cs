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
        GameManager.Instance.OnStageStarted += GameManager_OnStageStarted;
    }

    private void GameManager_OnStageStarted()
    {
        _playerCamera.gameObject.SetActive(false);
    }

    private void GameManager_OnStageChanged()
    {
        _playerCamera.gameObject.SetActive(true);
        SetToStage(GameManager.Instance.CurrentStage);
    }

    // private Vector3 _playerOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void SetToStage(BattleStage stage)
    {
        _stageCamera.Follow = stage.PointForPlayer;
    }
}