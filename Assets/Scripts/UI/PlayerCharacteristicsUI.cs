using System;
using TMPro;
using UnityEngine;

public class PlayerCharacteristicsUI : MonoBehaviour
{
    [SerializeField] private Player _player;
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
        _player.Characteristics.OnChanged += PlayerCharacteristics_OnChanged;
        _player.Healthable.OnHealthChanged += PlayerHealthable_OnHealthChanged;
    }

    private void PlayerCharacteristics_OnChanged()
    {
        _AttackText.text = $"ATK: {_player.Characteristics.Attack}";
        _magicAttackText.text = $"MATK: {_player.Characteristics.MagicAttack}";
        _defenseText.text = $"DEF: {_player.Characteristics.Defense}";
        _magicDefenseText.text = $"MDEF: {_player.Characteristics.MagicDefense}";
        _attackSpeedText.text = $"ATKSPD: {_player.Characteristics.AttackSpeed}";
        _speedText.text = $"SPD: {_player.Characteristics.Speed}";
        _attackRangeText.text = $"RNG: {_player.Characteristics.AttackRange}";
        Debug.Log("CC");
    }

    private void PlayerHealthable_OnHealthChanged(float health, float maxHealth)
    {
        _healthText.text = $"HP: {health}/{maxHealth}";
        Debug.Log("HC");

    }
}