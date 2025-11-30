using System;
using Saves;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

namespace DefaultNamespace
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private GameObject _continueButton;
        [SerializeField] private ScenesManager _scenesManager;

        private void Start()
        {
            // Debug.Log(YG2.saves.generalSave);
            // Debug.Log(YG2.saves.maxStageCount);
            _continueButton.SetActive(YG2.saves.generalSave is not null && !YG2.saves.generalSave.IsNull());
        }

        public void StartNewGame()
        {
            GameStartInfo.ResumeOldGame = false;
            _scenesManager.LoadGameScene();
        }

        public void ContinueLastGame()
        {
            GameStartInfo.ResumeOldGame = true;
            _scenesManager.LoadGameScene();
        }
    }
}