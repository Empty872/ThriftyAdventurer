using UnityEngine;
using UnityEngine.UI;

// [RequireComponent(typeof(Button))]
public class NextStageButtonUI : MonoBehaviour
{
    [SerializeField] private Button _button;
    public Button Button => _button;

    private void Awake()
    {
        _button.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // Debug.Log("Subscribed");
        GameController.Instance.OnStageChanged += GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted += GameManager_OnStageCompleted;
    }

    private void OnDisable()
    {
        // Debug.Log("Unsubscribed");
        GameController.Instance.OnStageChanged -= GameManager_OnStageChanged;
        GameController.Instance.OnStageCompleted -= GameManager_OnStageCompleted;
    }

    private void GameManager_OnStageChanged()
    {
        _button.gameObject.SetActive(false);
    }

    private void GameManager_OnStageCompleted()
    {
        // Debug.Log("OnStageCompleted");
        _button.gameObject.SetActive(true);
    }
}