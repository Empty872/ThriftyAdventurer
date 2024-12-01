using TMPro;
using UnityEngine;

public class NumberBlock : MonoBehaviour
{
    [SerializeField] private TextMeshPro _text;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    public int Number { get; private set; } = 2;

    public void LevelUp()
    {
        Number *= 2;
    }

    public void UpdateVisual()
    {
        _spriteRenderer.color = NumberColors.Instance.GetColor(Number);
        _text.text = Number.ToString();
    }
}