using System;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;

public abstract class SpecialGridCell : MonoBehaviour
{
    [SerializeField] private RectTransform _gridCell;
    [SerializeField] private Image _highlighting;
    private RectTransform _rectTransform;

    public float CellHeight => _rectTransform.sizeDelta.y;
    public float CellWidth => _rectTransform.sizeDelta.x;

    public Vector2 StartPoint => (Vector2)transform.position -
                                 new Vector2(CellWidth, CellHeight) * LevelGrid.GetScaledCellSize() / 64 / 2;
    public Vector2 EndPoint => (Vector2)transform.position +
                               new Vector2(CellWidth, CellHeight) * LevelGrid.GetScaledCellSize() / 64 / 2;

    public abstract BaseItem TryInteract(BaseItem item);


    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        Highlight(HighlightType.Neutral);
    }

    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
    }

    private void OnDisable()
    {
        MouseController.Instance.OnSelectedItemChanged -= MouseController_OnSelectedItemChanged;
    }

    protected abstract void MouseController_OnSelectedItemChanged(BaseItem item);

    protected void Highlight(HighlightType type)
    {
        _highlighting.color = GetColor(type);
        _highlighting.enabled = type is not HighlightType.Neutral;
    }

    public enum HighlightType
    {
        CanBeEquipped,
        Blocking,
        Blocked,
        Neutral
    }

    public Color GetColor(HighlightType highlightType)
    {
        return highlightType switch
        {
            HighlightType.CanBeEquipped => Color.green,
            HighlightType.Blocking => Color.yellow,
            HighlightType.Blocked => Color.red,
            HighlightType.Neutral => Color.white,
            _ => throw new ArgumentOutOfRangeException(nameof(highlightType), highlightType, null)
        };
    }
}