using System;
using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Healthable _healthable;
    [SerializeField] private Transform _filler;

    private void Start()
    {
    }

    private void OnEnable()
    {
        _healthable.OnHealthChanged += Healthable_OnHealthChanged;
    }
    private void OnDisable()
    {
        _healthable.OnHealthChanged -= Healthable_OnHealthChanged;
    }

    private void Healthable_OnHealthChanged(float health, float maxHealth)
    {
        var fillerScale = _filler.localScale;
        fillerScale.x = health / maxHealth;
        _filler.localScale = fillerScale;
        // var fillerPosition = _filler.localPosition;
        // fillerPosition.x = _maxFillerLength * (health / maxHealth - 1) / 2;
        // _filler.localPosition = fillerPosition;
        
    }
}