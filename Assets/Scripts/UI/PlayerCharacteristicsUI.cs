using DefaultNamespace;
using TMPro;
using UnityEngine;

public class PlayerCharacteristicsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _AttackText;
    [SerializeField] private TextMeshProUGUI _magicAttackText;
    [SerializeField] private TextMeshProUGUI _defenseText;
    [SerializeField] private TextMeshProUGUI _magicDefenseText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _speedText;
    [SerializeField] private TextMeshProUGUI _attackRangeText;
    public PlayerUnit CurrentUnit => PlayerUnitsController.Instance.CurrentUnit;

    private void OnEnable()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged += OnCurrentUnitChanged;
        if (CurrentUnit is not null)
        {
            CurrentUnit.Characteristics.OnChanged += PlayerCharacteristics_OnChanged;
            CurrentUnit.Characteristics.OnHealthChanged +=
                PlayerHealthable_OnHealthChanged;
        }
    }

    private void OnDisable()
    {
        PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    }

    private void OnCurrentUnitChanged(PlayerUnit oldUnit, PlayerUnit newUnit)
    {
        if (oldUnit is not null)
        {
            oldUnit.Characteristics.OnChanged -= PlayerCharacteristics_OnChanged;
            oldUnit.Characteristics.OnHealthChanged -= PlayerHealthable_OnHealthChanged;
        }

        UpdateCharacteristics();
        newUnit.Characteristics.OnChanged += PlayerCharacteristics_OnChanged;
        newUnit.Characteristics.OnHealthChanged += PlayerHealthable_OnHealthChanged;
    }

    private void PlayerCharacteristics_OnChanged()
    {
        UpdateCharacteristics();
    }

    private void PlayerHealthable_OnHealthChanged(float health, float maxHealth)
    {
        _healthText.text = $"HP: {(int)health}/{maxHealth}";
    }

    private void UpdateCharacteristics()
    {
        _healthText.text = $"HP: {(int)CurrentUnit.Characteristics.Health}/{CurrentUnit.Characteristics.MaxHealth}";
        _AttackText.text = $"ATK: {CurrentUnit.Characteristics.Attack}";
        _AttackText.text = $"ATK: {CurrentUnit.Characteristics.Attack}";
        _magicAttackText.text = $"MATK: {CurrentUnit.Characteristics.MagicAttack}";
        _defenseText.text = $"DEF: {CurrentUnit.Characteristics.Defense}";
        _magicDefenseText.text = $"MDEF: {CurrentUnit.Characteristics.MagicDefense}";
        _attackSpeedText.text = $"ATKSPD: {CurrentUnit.Characteristics.AttackSpeed}";
        _speedText.text = $"SPD: {CurrentUnit.Characteristics.Speed}";
        _attackRangeText.text = $"RNG: {CurrentUnit.Characteristics.AttackRange}";
    }
}