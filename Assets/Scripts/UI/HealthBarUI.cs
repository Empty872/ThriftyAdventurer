using System;
using UnityEngine;
using UnityEngine.Serialization;

public class HealthBarUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Characteristics _characterisctics;
    [SerializeField] private Transform _filler;

    private void Start()
    {
    }

    private void OnEnable()
    {
        _characterisctics.OnHealthChanged += CharacteriscticsOnHealthChanged;
    }

    private void OnDisable()
    {
        _characterisctics.OnHealthChanged -= CharacteriscticsOnHealthChanged;
    }

    private void CharacteriscticsOnHealthChanged(float health, float maxHealth)
    {
        var fillerScale = _filler.localScale;
        if (maxHealth == 0)
        {
            fillerScale.x = 1;
        }
        else
        {
            fillerScale.x = health / maxHealth;
        }
        _filler.localScale = fillerScale;
    }
}