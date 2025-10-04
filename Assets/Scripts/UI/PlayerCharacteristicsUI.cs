using TMPro;
using UnityEngine;

public class PlayerCharacteristicsUI : MonoBehaviour
{
    [SerializeField] private PlayerUnit playerUnit;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _AttackText;
    [SerializeField] private TextMeshProUGUI _magicAttackText;
    [SerializeField] private TextMeshProUGUI _defenseText;
    [SerializeField] private TextMeshProUGUI _magicDefenseText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _speedText;
    [SerializeField] private TextMeshProUGUI _attackRangeText;

    private void OnEnable()
    {
        playerUnit.Characteristics.OnChanged += PlayerCharacteristics_OnChanged;
        playerUnit.Characteristics.OnHealthChanged += PlayerHealthable_OnHealthChanged;
    }

    private void PlayerCharacteristics_OnChanged()
    {
        _AttackText.text = $"ATK: {playerUnit.Characteristics.Attack}";
        _magicAttackText.text = $"MATK: {playerUnit.Characteristics.MagicAttack}";
        _defenseText.text = $"DEF: {playerUnit.Characteristics.Defense}";
        _magicDefenseText.text = $"MDEF: {playerUnit.Characteristics.MagicDefense}";
        _attackSpeedText.text = $"ATKSPD: {playerUnit.Characteristics.AttackSpeed}";
        _speedText.text = $"SPD: {playerUnit.Characteristics.Speed}";
        _attackRangeText.text = $"RNG: {playerUnit.Characteristics.AttackRange}";
    }

    private void PlayerHealthable_OnHealthChanged(float health, float maxHealth)
    {
        _healthText.text = $"HP: {(int)health}/{maxHealth}";
    }
}