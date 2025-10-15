using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Transform _filler;

    private void OnEnable()
    {
        _unit.Characteristics.OnHealthChanged += CharacteristicsStructOnHealthChanged;
    }

    private void OnDisable()
    {
        _unit.Characteristics.OnHealthChanged -= CharacteristicsStructOnHealthChanged;
    }

    private void CharacteristicsStructOnHealthChanged(float health, float maxHealth)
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