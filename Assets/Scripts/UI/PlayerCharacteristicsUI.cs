using System;
using DefaultNamespace;
using DefaultNamespace.Battle;
using DefaultNamespace.UI;
using TMPro;
using UnityEngine;

public class PlayerCharacteristicsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _attackText;
    [SerializeField] private TextMeshProUGUI _magicAttackText;
    [SerializeField] private TextMeshProUGUI _defenseText;
    [SerializeField] private TextMeshProUGUI _magicDefenseText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _speedText;
    [SerializeField] private TextMeshProUGUI _attackRangeText;
    [SerializeField] private TextMeshProUGUI _evasionChanceText;
    [SerializeField] private TextMeshProUGUI _critChanceText;
    public PlayerUnit CurrentUnit => PlayerUnitsController.Instance.CurrentUnit;

    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged += MouseController_OnHoveredItemChanged;
        PlayerUnitsController.Instance.OnCurrentUnitChanged += OnCurrentUnitChanged;
        if (CurrentUnit is not null)
        {
            UpdateCharacteristics();
            CurrentUnit.Characteristics.OnChanged += PlayerCharacteristics_OnChanged;
            CurrentUnit.Characteristics.OnHealthChanged +=
                PlayerHealthable_OnHealthChanged;
        }
    }


    private void OnDisable()
    {
        MouseController.Instance.OnSelectedItemChanged -= MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged -= MouseController_OnHoveredItemChanged;
        PlayerUnitsController.Instance.OnCurrentUnitChanged -= OnCurrentUnitChanged;
    }

    private void OnCurrentUnitChanged(PlayerUnit oldUnit, PlayerUnit newUnit)
    {
        if (oldUnit is not null)
        {
            oldUnit.Characteristics.OnChanged -= PlayerCharacteristics_OnChanged;
            oldUnit.Characteristics.OnHealthChanged -= PlayerHealthable_OnHealthChanged;
        }

        UpdateCharacteristics(MouseController.Instance.GetActiveImaginaryItem());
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
        _healthText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _attackText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _magicAttackText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _defenseText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _magicDefenseText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _attackSpeedText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _speedText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _attackRangeText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _evasionChanceText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _critChanceText.color = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        _healthText.text =
            $"{UniversalCharacteristicsStruct.HealthName}: {(int)CurrentUnit.Characteristics.Health}/{CurrentUnit.Characteristics.MaxHealth}";
        _attackText.text = $"{UniversalCharacteristicsStruct.AttackName}: {CurrentUnit.Characteristics.Attack}";
        _magicAttackText.text =
            $"{UniversalCharacteristicsStruct.MagicAttackName}: {CurrentUnit.Characteristics.MagicAttack}";
        _defenseText.text = $"{UniversalCharacteristicsStruct.DefenseName}: {CurrentUnit.Characteristics.Defense}";
        _magicDefenseText.text =
            $"{UniversalCharacteristicsStruct.MagicDefenseName}: {CurrentUnit.Characteristics.MagicDefense}";
        _attackSpeedText.text =
            $"{UniversalCharacteristicsStruct.AttackSpeedName}: {CurrentUnit.Characteristics.AttackSpeed}";
        _speedText.text = $"{UniversalCharacteristicsStruct.SpeedName}: {CurrentUnit.Characteristics.Speed}";
        _attackRangeText.text =
            $"{UniversalCharacteristicsStruct.AttackRangeName}: {Math.Round(CurrentUnit.Characteristics.AttackRange, 1)}";
        _evasionChanceText.text =
            $"{UniversalCharacteristicsStruct.EvasionChanceName}: {CurrentUnit.Characteristics.EvasionChance} %";
        _critChanceText.text =
            $"{UniversalCharacteristicsStruct.CritChanceName}: {CurrentUnit.Characteristics.CritChance} %";
    }

    private void UpdateCharacteristics(ImaginaryItem selectedItem)
    {
        if (selectedItem is null)
        {
            UpdateCharacteristics();
            return;
        }

        if (selectedItem.EquipmentItemData is null)
        {
            return;
        }

        var slotTypes = Equipment.GetEquipmentSlotTypes(selectedItem.EquipmentItemData.EquipmentType);
        if (slotTypes.Count > 1)
        {
            return;
        }

        var blockedBy = CurrentUnit.Equipment.GetEquipmentSlot(slotTypes[0]).BlockedBy;
        if (blockedBy is not null)
        {
            return;
        }

        var itemCharacteristics = selectedItem.EquipmentItemData.LevelCharacteristics[selectedItem.Level]
            .CharacteristicsStruct;
        var characteristicsChanges = itemCharacteristics;
        var oldItem = CurrentUnit.Equipment.GetEquipmentSlot(slotTypes[0]).Item;
        if (oldItem is not null)
        {
            characteristicsChanges -= oldItem.Characteristics.CharacteristicsStruct;
        }


        foreach (var extraSlotType in selectedItem.EquipmentItemData.ExtraSlots)
        {
            var item = CurrentUnit.Equipment.GetEquipmentSlot(extraSlotType).Item;
            if (item is not null)
            {
                characteristicsChanges -= item.Characteristics.CharacteristicsStruct;
            }
        }


        string healthChange = "";
        var maxHealthColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string attackChange = "";
        var attackColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string magicAttackChange = "";
        var magicAttackColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string defenseChange = "";
        var defenseColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string magicDefenseChange = "";
        var magicDefenseColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string attackSpeedChange = "";
        var attackSpeedColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string speedChange = "";
        var speedColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string attackRangeChange = "";
        var attackRangeColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string evasionChanceChange = "";
        var evasionChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);
        string critChanceChange = "";
        var critChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.Neutral);

        if (characteristicsChanges.MaxHealth > 0)
        {
            maxHealthColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);
            healthChange = $" + {characteristicsChanges.MaxHealth}";
        }
        else if (characteristicsChanges.MaxHealth < 0)
        {
            maxHealthColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            healthChange = $" - {Mathf.Abs(characteristicsChanges.MaxHealth)}";
        }

        if (characteristicsChanges.Attack > 0)
        {
            attackColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            attackChange = $" + {characteristicsChanges.Attack}";
        }
        else if (characteristicsChanges.Attack < 0)
        {
            attackColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            attackChange = $" - {Mathf.Abs(characteristicsChanges.Attack)}";
        }

        if (characteristicsChanges.MagicAttack > 0)
        {
            magicAttackColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            magicAttackChange = $" + {characteristicsChanges.MagicAttack}";
        }
        else if (characteristicsChanges.MagicAttack < 0)
        {
            magicAttackColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            magicAttackChange = $" - {Mathf.Abs(characteristicsChanges.MagicAttack)}";
        }

        if (characteristicsChanges.Defense > 0)
        {
            defenseColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            defenseChange = $" + {characteristicsChanges.Defense}";
        }
        else if (characteristicsChanges.Defense < 0)
        {
            defenseColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            defenseChange = $" - {Mathf.Abs(characteristicsChanges.Defense)}";
        }

        if (characteristicsChanges.MagicDefense > 0)
        {
            magicDefenseColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            magicDefenseChange = $" + {characteristicsChanges.MagicDefense}";
        }
        else if (characteristicsChanges.MagicDefense < 0)
        {
            magicDefenseColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            magicDefenseChange = $" - {Mathf.Abs(characteristicsChanges.MagicDefense)}";
        }

        if (characteristicsChanges.AttackSpeed > 0)
        {
            attackSpeedColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            attackSpeedChange = $" + {(int)(characteristicsChanges.AttackSpeed)}";
        }
        else if (characteristicsChanges.AttackSpeed < 0)
        {
            attackSpeedColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            attackSpeedChange = $" - {Mathf.Abs(characteristicsChanges.AttackSpeed)}";
        }

        if (characteristicsChanges.Speed > 0)
        {
            speedColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);

            speedChange = $" + {characteristicsChanges.Speed}";
        }
        else if (characteristicsChanges.Speed < 0)
        {
            speedColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);

            speedChange = $" - {Mathf.Abs(characteristicsChanges.Speed)}";
        }

        if (characteristicsChanges.AttackRange > 0)
        {
            attackRangeColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);
            attackRangeChange = $" + {characteristicsChanges.AttackRange}";
        }
        else if (characteristicsChanges.AttackRange < 0)
        {
            attackRangeColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            attackRangeChange = $" - {Mathf.Abs(characteristicsChanges.AttackRange)}";
        }

        if (characteristicsChanges.EvasionChance > 0)
        {
            evasionChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);
            evasionChanceChange = $" + {characteristicsChanges.EvasionChance}";
        }
        else if (characteristicsChanges.EvasionChance < 0)
        {
            evasionChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            evasionChanceChange = $" - {Mathf.Abs(characteristicsChanges.EvasionChance)}";
        }

        if (characteristicsChanges.CritChance > 0)
        {
            critChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive);
            critChanceChange = $" + {characteristicsChanges.CritChance}";
        }
        else if (characteristicsChanges.CritChance < 0)
        {
            critChanceColor = DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            critChanceChange = $" - {Mathf.Abs(characteristicsChanges.CritChance)}";
        }

        _healthText.color = maxHealthColor;
        _attackText.color = attackColor;
        _magicAttackText.color = magicAttackColor;
        _defenseText.color = defenseColor;
        _magicDefenseText.color = magicDefenseColor;
        _attackSpeedText.color = attackSpeedColor;
        _speedText.color = speedColor;
        _attackRangeText.color = attackRangeColor;
        _evasionChanceText.color = evasionChanceColor;
        _critChanceText.color = critChanceColor;
        _healthText.text =
            $"{UniversalCharacteristicsStruct.HealthName}: {(int)CurrentUnit.Characteristics.Health}/{CurrentUnit.Characteristics.MaxHealth} {healthChange}";
        _attackText.text =
            $"{UniversalCharacteristicsStruct.AttackName}: {CurrentUnit.Characteristics.Attack} {attackChange}";
        _magicAttackText.text =
            $"{UniversalCharacteristicsStruct.MagicAttackName}: {CurrentUnit.Characteristics.MagicAttack} {magicAttackChange}";
        _defenseText.text =
            $"{UniversalCharacteristicsStruct.DefenseName}: {CurrentUnit.Characteristics.Defense} {defenseChange}";
        _magicDefenseText.text =
            $"{UniversalCharacteristicsStruct.MagicDefenseName}: {CurrentUnit.Characteristics.MagicDefense} {magicDefenseChange}";
        _attackSpeedText.text =
            $"{UniversalCharacteristicsStruct.AttackSpeedName}: {CurrentUnit.Characteristics.AttackSpeed} {attackSpeedChange}";
        _speedText.text =
            $"{UniversalCharacteristicsStruct.SpeedName}: {CurrentUnit.Characteristics.Speed} {speedChange}";
        _attackRangeText.text =
            $"{UniversalCharacteristicsStruct.AttackRangeName}: {Math.Round(CurrentUnit.Characteristics.AttackRange, 1)} {attackRangeChange}";
        _evasionChanceText.text =
            $"{UniversalCharacteristicsStruct.EvasionChanceName}: {CurrentUnit.Characteristics.EvasionChance}{evasionChanceChange} %";
        _critChanceText.text =
            $"{UniversalCharacteristicsStruct.CritChanceName}: {CurrentUnit.Characteristics.CritChance}{critChanceChange} %";
    }


    private void MouseController_OnSelectedItemChanged(BaseItem item)
    {
        UpdateCharacteristics(MouseController.Instance.GetActiveImaginaryItem());
    }

    private void MouseController_OnHoveredItemChanged(MouseController.OnHoveredItemChangedEventArgs obj)
    {
        if (obj.IsSpecialGridCell)
        {
            return;
        }

        UpdateCharacteristics(MouseController.Instance.GetActiveImaginaryItem());
    }
}