using DefaultNamespace;
using DefaultNamespace.Battle;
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
    private readonly Color _neutralColor = Color.white;
    private readonly Color _positiveColor = Color.green;
    private readonly Color _negativeColor = Color.red;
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
        _healthText.color = _neutralColor;
        _attackText.color = _neutralColor;
        _magicAttackText.color = _neutralColor;
        _defenseText.color = _neutralColor;
        _magicDefenseText.color = _neutralColor;
        _attackSpeedText.color = _neutralColor;
        _speedText.color = _neutralColor;
        _attackRangeText.color = _neutralColor;
        _healthText.text = $"HP: {(int)CurrentUnit.Characteristics.Health}/{CurrentUnit.Characteristics.MaxHealth}";
        _attackText.text = $"ATK: {CurrentUnit.Characteristics.Attack}";
        _magicAttackText.text = $"MATK: {CurrentUnit.Characteristics.MagicAttack}";
        _defenseText.text = $"DEF: {CurrentUnit.Characteristics.Defense}";
        _magicDefenseText.text = $"MDEF: {CurrentUnit.Characteristics.MagicDefense}";
        _attackSpeedText.text = $"ATKSPD: {CurrentUnit.Characteristics.AttackSpeed}";
        _speedText.text = $"SPD: {CurrentUnit.Characteristics.Speed}";
        _attackRangeText.text = $"RNG: {CurrentUnit.Characteristics.AttackRange}";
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

        var itemCharacteristics = selectedItem.EquipmentItemData.LevelCharacteristics[selectedItem.Level].CharacteristicsStruct;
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
        var maxHealthColor = _neutralColor;
        string attackChange = "";
        var attackColor = _neutralColor;

        string magicAttackChange = "";
        var magicAttackColor = _neutralColor;

        string defenseChange = "";
        var defenseColor = _neutralColor;

        string magicDefenseChange = "";
        var magicDefenseColor = _neutralColor;

        string attackSpeedChange = "";
        var attackSpeedColor = _neutralColor;

        string speedChange = "";
        var speedColor = _neutralColor;

        string attackRangeChange = "";
        var attackRangeColor = _neutralColor;

        if (characteristicsChanges.MaxHealth > 0)
        {
            maxHealthColor = _positiveColor;
            healthChange = $" + {characteristicsChanges.MaxHealth}";
        }
        else if (characteristicsChanges.MaxHealth < 0)
        {
            maxHealthColor = _negativeColor;
            healthChange = $" - {Mathf.Abs(characteristicsChanges.MaxHealth)}";
        }

        if (characteristicsChanges.Attack > 0)
        {
            attackColor = _positiveColor;

            attackChange = $" + {characteristicsChanges.Attack}";
        }
        else if (characteristicsChanges.Attack < 0)
        {
            attackColor = _negativeColor;

            attackChange = $" - {Mathf.Abs(characteristicsChanges.Attack)}";
        }

        if (characteristicsChanges.MagicAttack > 0)
        {
            magicAttackColor = _positiveColor;

            magicAttackChange = $" + {characteristicsChanges.MagicAttack}";
        }
        else if (characteristicsChanges.MagicAttack < 0)
        {
            magicAttackColor = _negativeColor;

            magicAttackChange = $" - {Mathf.Abs(characteristicsChanges.MagicAttack)}";
        }

        if (characteristicsChanges.Defense > 0)
        {
            defenseColor = _positiveColor;

            defenseChange = $" + {characteristicsChanges.Defense}";
        }
        else if (characteristicsChanges.Defense < 0)
        {
            defenseColor = _negativeColor;

            defenseChange = $" - {Mathf.Abs(characteristicsChanges.Defense)}";
        }

        if (characteristicsChanges.MagicDefense > 0)
        {
            magicDefenseColor = _positiveColor;

            magicDefenseChange = $" + {characteristicsChanges.MagicDefense}";
        }
        else if (characteristicsChanges.MagicDefense < 0)
        {
            magicDefenseColor = _negativeColor;

            magicDefenseChange = $" - {Mathf.Abs(characteristicsChanges.MagicDefense)}";
        }

        if (characteristicsChanges.AttackSpeed > 0)
        {
            attackSpeedColor = _positiveColor;

            attackSpeedChange = $" + {characteristicsChanges.AttackSpeed}";
        }
        else if (characteristicsChanges.AttackSpeed < 0)
        {
            attackSpeedColor = _negativeColor;

            attackSpeedChange = $" - {Mathf.Abs(characteristicsChanges.AttackSpeed)}";
        }

        if (characteristicsChanges.Speed > 0)
        {
            speedColor = _positiveColor;

            speedChange = $" + {characteristicsChanges.Speed}";
        }
        else if (characteristicsChanges.Speed < 0)
        {
            speedColor = _negativeColor;

            speedChange = $" - {Mathf.Abs(characteristicsChanges.Speed)}";
        }

        if (characteristicsChanges.AttackRange > 0)
        {
            attackRangeColor = _positiveColor;
            attackRangeChange = $" + {characteristicsChanges.AttackRange}";
        }
        else if (characteristicsChanges.AttackRange < 0)
        {
            attackRangeColor = _negativeColor;

            attackRangeChange = $" - {Mathf.Abs(characteristicsChanges.AttackRange)}";
        }

        _healthText.color = maxHealthColor;
        _attackText.color = attackColor;
        _magicAttackText.color = magicAttackColor;
        _defenseText.color = defenseColor;
        _magicDefenseText.color = magicDefenseColor;
        _attackSpeedText.color = attackSpeedColor;
        _speedText.color = speedColor;
        _attackRangeText.color = attackRangeColor;
        _healthText.text =
            $"HP: {(int)CurrentUnit.Characteristics.Health}/{CurrentUnit.Characteristics.MaxHealth} {healthChange}";
        _attackText.text = $"ATK: {CurrentUnit.Characteristics.Attack} {attackChange}";
        _magicAttackText.text = $"MATK: {CurrentUnit.Characteristics.MagicAttack} {magicAttackChange}";
        _defenseText.text = $"DEF: {CurrentUnit.Characteristics.Defense} {defenseChange}";
        _magicDefenseText.text = $"MDEF: {CurrentUnit.Characteristics.MagicDefense} {magicDefenseChange}";
        _attackSpeedText.text = $"ATKSPD: {CurrentUnit.Characteristics.AttackSpeed} {attackSpeedChange}";
        _speedText.text = $"SPD: {CurrentUnit.Characteristics.Speed} {speedChange}";
        _attackRangeText.text = $"RNG: {CurrentUnit.Characteristics.AttackRange} {attackRangeChange}";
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