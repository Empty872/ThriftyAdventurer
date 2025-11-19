using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DefaultNamespace;
using DefaultNamespace.UI;
using TMPro;
using UnityEngine;

public class WeaponInfoUI : MonoBehaviour
{
    [SerializeField] private GameObject _backgroundImage;
    [SerializeField] private TextMeshProUGUI _nameText;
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


    private void Awake()
    {
        HideInfo();
    }


    protected void SetInfo(BaseItem item)
    {
        SetInfo(ImaginaryItem.Create(item));
    }

    protected void SetInfo(ImaginaryItem item)
    {
        HideInfo();
        if (item is null) return;
        if (item.EquipmentItemData is not null)
        {
            SetEquipmentInfo(item);
        }
        else if (item.ConsumableItemData is not null)
        {
            SetConsumableInfo(item);
        }
    }

    protected void SetConsumableInfo(ImaginaryItem item)
    {
        HideInfo();
        if (item is null) return;
        var baseItemData = item.ItemData;
        var consumableItemData = item.ConsumableItemData;
        _nameText.text = baseItemData.Name;
        var healthText = "";
        if (consumableItemData.RestoringHealthPercent != 0)
        {
            var value = consumableItemData.RestoringHealthPercent;
            var color = value >= 0
                ? DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive)
                : DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            var colorText = ColorUtility.ToHtmlStringRGB(color);
            var sign = value >= 0 ? "+" : "-";
            healthText =
                new string($"HP: <color=#{colorText}>{sign}{consumableItemData.RestoringHealthPercent * 100}%</color>");
        }

        if (consumableItemData.RestoringHealthCount != 0)
        {
            var value = consumableItemData.RestoringHealthCount;
            var color = value >= 0
                ? DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive)
                : DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
            var colorText = ColorUtility.ToHtmlStringRGB(color);
            var sign = value >= 0 ? "+" : "-";
            healthText = new string($"HP: <color=#{colorText}>{sign}{consumableItemData.RestoringHealthCount}</color>");
        }

        _nameText.gameObject.SetActive(true);
        _backgroundImage.SetActive(true);
        ShowParameter(ref _healthText, healthText);
    }

    protected void SetEquipmentInfo(ImaginaryItem item)
    {
        HideInfo();
        if (item is null) return;
        var baseItemData = item.ItemData;
        var equipmentItemData = item.EquipmentItemData;
        _nameText.text = baseItemData.Name;
        var healthText = new string($"{UniversalCharacteristicsStruct.HealthName}: ");
        var needShowHealthText = false;
        var attackText = new string($"{UniversalCharacteristicsStruct.AttackName}: ");
        var needShowAttackText = false;
        var magicAttackText = new string($"{UniversalCharacteristicsStruct.MagicAttackName}: ");
        var needShowMagicAttackText = false;
        var defenseText = new string($"{UniversalCharacteristicsStruct.DefenseName}: ");
        var needShowDefenseText = false;
        var magicDefenseText = new string($"{UniversalCharacteristicsStruct.MagicDefenseName}: ");
        var needShowMagicDefenseText = false;
        var attackSpeedText = new string($"{UniversalCharacteristicsStruct.AttackSpeedName}: ");
        var needShowAttackSpeedText = false;
        var speedText = new string($"{UniversalCharacteristicsStruct.SpeedName}: ");
        var needShowSpeedText = false;
        var attackRangeText = new string($"{UniversalCharacteristicsStruct.AttackRangeName}: ");
        var needShowAttackRangeText = false;
        var evasionChanceText = new string($"{UniversalCharacteristicsStruct.EvasionChanceName}: ");
        var needShowEvasionChanceText = false;
        var critChanceText = new string($"{UniversalCharacteristicsStruct.CritChanceName}: ");
        var needShowCritChanceText = false;
        // var isFirst = true;
        var healthValues = new Dictionary<int, float>();
        var attackValues = new Dictionary<int, float>();
        var magicAttackValues = new Dictionary<int, float>();
        var defenseValues = new Dictionary<int, float>();
        var magicDefenseValues = new Dictionary<int, float>();
        var attackSpeedValues = new Dictionary<int, float>();
        var speedValues = new Dictionary<int, float>();
        var attackRangeValues = new Dictionary<int, float>();
        var evasionChanceValues = new Dictionary<int, float>();
        var critChanceValues = new Dictionary<int, float>();
        foreach (var levelCharacteristics in equipmentItemData.LevelCharacteristics)
        {
            var characteristics = levelCharacteristics.Value.CharacteristicsStruct;
            healthValues.Add(levelCharacteristics.Key, characteristics.MaxHealth);
            attackValues.Add(levelCharacteristics.Key, characteristics.Attack);
            magicAttackValues.Add(levelCharacteristics.Key, characteristics.MagicAttack);
            defenseValues.Add(levelCharacteristics.Key, characteristics.Defense);
            magicDefenseValues.Add(levelCharacteristics.Key, characteristics.MagicDefense);
            attackSpeedValues.Add(levelCharacteristics.Key, characteristics.AttackSpeed);
            speedValues.Add(levelCharacteristics.Key, characteristics.Speed);
            attackRangeValues.Add(levelCharacteristics.Key, characteristics.AttackRange);
            evasionChanceValues.Add(levelCharacteristics.Key, characteristics.EvasionChance);
            critChanceValues.Add(levelCharacteristics.Key, characteristics.CritChance);
        }

        healthText += GetString(healthValues, item.Level, ref needShowHealthText);
        attackText += GetString(attackValues, item.Level, ref needShowAttackText);
        magicAttackText += GetString(magicAttackValues, item.Level, ref needShowMagicAttackText);
        defenseText += GetString(defenseValues, item.Level, ref needShowDefenseText);
        magicDefenseText += GetString(magicDefenseValues, item.Level, ref needShowMagicDefenseText);
        attackSpeedText += GetString(attackSpeedValues, item.Level, ref needShowAttackSpeedText);
        speedText += GetString(speedValues, item.Level, ref needShowSpeedText);
        attackRangeText += GetString(attackRangeValues, item.Level, ref needShowAttackRangeText);
        evasionChanceText += $"{GetString(evasionChanceValues, item.Level, ref needShowEvasionChanceText)} %";
        critChanceText += $"{GetString(critChanceValues, item.Level, ref needShowCritChanceText)} %";

        _nameText.gameObject.SetActive(true);
        _backgroundImage.SetActive(true);
        if (needShowHealthText) ShowParameter(ref _healthText, healthText);
        if (needShowAttackText) ShowParameter(ref _attackText, attackText);
        if (needShowMagicAttackText) ShowParameter(ref _magicAttackText, magicAttackText);
        if (needShowDefenseText) ShowParameter(ref _defenseText, defenseText);
        if (needShowMagicDefenseText) ShowParameter(ref _magicDefenseText, magicDefenseText);
        if (needShowAttackSpeedText) ShowParameter(ref _attackSpeedText, attackSpeedText);
        if (needShowSpeedText) ShowParameter(ref _speedText, speedText);
        if (needShowAttackRangeText) ShowParameter(ref _attackRangeText, attackRangeText);
        if (needShowEvasionChanceText) ShowParameter(ref _evasionChanceText, evasionChanceText);
        if (needShowCritChanceText) ShowParameter(ref _critChanceText, critChanceText);
    }

    private void HideInfo()
    {
        _backgroundImage.SetActive(false);
        _nameText.gameObject.SetActive(false);
        _healthText.gameObject.SetActive(false);
        _attackText.gameObject.SetActive(false);
        _magicAttackText.gameObject.SetActive(false);
        _defenseText.gameObject.SetActive(false);
        _magicDefenseText.gameObject.SetActive(false);
        _attackSpeedText.gameObject.SetActive(false);
        _speedText.gameObject.SetActive(false);
        _attackRangeText.gameObject.SetActive(false);
        _evasionChanceText.gameObject.SetActive(false);
        _critChanceText.gameObject.SetActive(false);
    }

    private string GetString(Dictionary<int, float> levelToValueDictionary, int level, ref bool needShow)
    {
        var firstValue = levelToValueDictionary.Values.ToList()[0];
        var color = firstValue >= 0
            ? DataHolder.Instance.GetColor(CharacteristicColor.Positive)
            : DataHolder.Instance.GetColor(CharacteristicColor.Negative);
        var selectedColor = firstValue >= 0
            ? DataHolder.Instance.GetColor(CharacteristicColor.SelectedPositive)
            : DataHolder.Instance.GetColor(CharacteristicColor.SelectedNegative);
        var colorText = ColorUtility.ToHtmlStringRGB(color);
        var selectedColorText = ColorUtility.ToHtmlStringRGB(selectedColor);

        needShow = true;
        var sign = firstValue >= 0 ? "+" : "-";
        var coloredSign = $"<color=#{colorText}>{sign}</color>";
        if (levelToValueDictionary.Values.All(value => Math.Abs(value - firstValue) < 0.0001f))
        {
            if (firstValue == 0)
            {
                needShow = false;
                return null;
            }

            return $"<color=#{selectedColorText}>{sign}{Mathf.Abs(firstValue)}</color>";
        }

        var result = new StringBuilder($"{coloredSign}");
        var keys = levelToValueDictionary.Keys.ToList();
        for (int i = keys.First(); i < keys.Last() + 1; i++)
        {
            if (i != keys.First())
            {
                result.Append("/");
            }

            var finalColorText = i == level ? selectedColorText : colorText;
            var textValue = $"<color=#{finalColorText}>{Mathf.Abs(levelToValueDictionary[i])}</color>";
            result.Append(textValue);
        }

        return result.ToString();
    }

    private void ShowParameter(ref TextMeshProUGUI textMeshProUGUI, string text)
    {
        textMeshProUGUI.text = text;
        textMeshProUGUI.gameObject.SetActive(true);
    }
}

public class ImaginaryItem
{
    public BaseItemData ItemData { get; private set; }
    public EquipmentItemData EquipmentItemData { get; private set; }
    public ConsumableItemData ConsumableItemData { get; private set; }
    public int Level { get; private set; }

    public static ImaginaryItem Create(BaseItem item)
    {
        if (item is null)
        {
            return null;
        }

        EquipmentItemData equipmentItemData = null;
        ConsumableItemData consumableItemData = null;
        int level = 0;
        if (item.TryGetComponent(out EquipmentItem equipmentItem))
        {
            equipmentItemData = equipmentItem.EquipmentItemData;
            level = equipmentItem.Level;
        }

        if (item.TryGetComponent(out ConsumableItem consumableItem))
        {
            consumableItemData = consumableItem.ConsumableItemData;
        }


        // GetComponent<EquipmentItem>() is not null){}} 
        return new ImaginaryItem
        {
            ItemData = item.ItemData,
            EquipmentItemData = equipmentItemData,
            Level = level,
            ConsumableItemData = consumableItemData
        };
    }

    public static ImaginaryItem Create(UniversalItem universalItem)
    {
        if (universalItem is null)
        {
            return null;
        }

        var itemData = universalItem.BaseItem.ItemData;
        EquipmentItemData equipmentItemData = null;
        ConsumableItemData consumableItemData = null;
        var level = universalItem.Level;
        if (universalItem.BaseItem.TryGetComponent(out EquipmentItem equipmentItem))
        {
            equipmentItemData = equipmentItem.EquipmentItemData;
        }

        if (universalItem.BaseItem.TryGetComponent(out ConsumableItem consumableItem))
        {
            consumableItemData = consumableItem.ConsumableItemData;
        }

        return new ImaginaryItem
        {
            ItemData = itemData,
            EquipmentItemData = equipmentItemData,
            ConsumableItemData = consumableItemData,
            Level = level
        };
    }

    public static ImaginaryItem Create(ConsumableItem consumableItem)
    {
        if (consumableItem is null)
        {
            return null;
        }

        return new ImaginaryItem
        {
            ItemData = consumableItem.GetComponent<BaseItem>().ItemData,
            ConsumableItemData = consumableItem.ConsumableItemData
        };
    }

    public static bool operator ==(ImaginaryItem a, ImaginaryItem b)
    {
        if (a is null && b is null)
        {
            return true;
        }

        if (a is null || b is null)
        {
            return false;
        }

        return a.ItemData == b.ItemData && a.EquipmentItemData == b.EquipmentItemData && a.Level == b.Level &&
               a.ConsumableItemData == b.ConsumableItemData;
    }

    public static bool operator !=(ImaginaryItem imaginaryItem, ImaginaryItem b)
    {
        return !(imaginaryItem == b);
    }

    public static bool operator ==(ImaginaryItem imaginaryItem, BaseItem item)
    {
        if (imaginaryItem is null && item is null)
        {
            return true;
        }

        if (imaginaryItem is null || item is null)
        {
            return false;
        }

        return imaginaryItem.ItemData == item.ItemData;
    }

    public static bool operator !=(ImaginaryItem imaginaryItem, BaseItem item)
    {
        return !(imaginaryItem == item);
    }

    public static bool operator ==(BaseItem item, ImaginaryItem imaginaryItem)
    {
        return imaginaryItem == item;
    }

    public static bool operator !=(BaseItem item, ImaginaryItem imaginaryItem)
    {
        return !(imaginaryItem == item);
    }
}