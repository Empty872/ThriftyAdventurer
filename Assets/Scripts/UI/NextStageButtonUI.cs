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
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted += GameManager_OnStageCompleted;
    }

    private void GameManager_OnStageChanged()
    {
        gameObject.SetActive(false);
    }

    private void GameManager_OnStageCompleted()
    {
        gameObject.SetActive(true);
    }
}