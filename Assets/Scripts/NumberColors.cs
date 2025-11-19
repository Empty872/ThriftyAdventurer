using System;
using System.Collections.Generic;
using UnityEngine;

public class NumberColors : MonoSingleton<NumberColors>
{
    [SerializeField] private List<NumberColor> _numberColors = new();
    private Dictionary<int, Color> _dictionary = new();

    protected override void Awake()
    {
        base.Awake();
        foreach (var element in _numberColors)
        {
            _dictionary.Add(element.Number, element.Color);
        }
    }

    public Color GetColor(int number) => _dictionary[number];
}

[Serializable]
public struct NumberColor
{
    [SerializeField] private int _number;
    [SerializeField] private Color _color;
    public int Number => _number;
    public Color Color => _color;
}