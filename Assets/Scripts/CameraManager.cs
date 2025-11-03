using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoSingleton<CameraManager>
{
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