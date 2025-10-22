using System.Text;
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

    private void Awake()
    {
        HideInfo();
    }

    protected void SetInfo(ItemData itemData, int level)
    {
        SetInfo(ImaginaryItem.Create(itemData, level));
    }

    protected void SetInfo(Item item)
    {
        SetInfo(ImaginaryItem.Create(item));
    }

    protected void SetInfo(ImaginaryItem item)
    {
        HideInfo();
        if (item is null) return;
        var itemData = item.ItemData;
        _nameText.text = itemData.Name;
        var healthText = new StringBuilder("HP: ");
        var needShowHealthText = false;
        var attackText = new StringBuilder("ATK: ");
        var needShowAttackText = false;
        var magicAttackText = new StringBuilder("MATK: ");
        var needShowMagicAttackText = false;
        var defenseText = new StringBuilder("DEF: ");
        var needShowDefenseText = false;
        var magicDefenseText = new StringBuilder("MDEF: ");
        var needShowMagicDefenseText = false;
        var attackSpeedText = new StringBuilder("ATKSPD: ");
        var needShowAttackSpeedText = false;
        var speedText = new StringBuilder("SPD: ");
        var needShowSpeedText = false;
        var attackRangeText = new StringBuilder("RNG: ");
        var needShowAttackRangeText = false;
        var isFirst = true;
        foreach (var levelCharacteristics in itemData.LevelCharacteristics)
        {
            var characteristics = levelCharacteristics.Value.CharacteristicsStruct;
            var needColor = levelCharacteristics.Key == item.Level;
            SetStringBuilder(ref healthText, characteristics.MaxHealth, isFirst, needColor, ref needShowHealthText);
            SetStringBuilder(ref attackText, characteristics.Attack, isFirst, needColor, ref needShowAttackText);
            SetStringBuilder(ref magicAttackText, characteristics.MagicAttack, isFirst, needColor,
                ref needShowMagicAttackText);
            SetStringBuilder(ref defenseText, characteristics.Defense, isFirst, needColor, ref needShowDefenseText);
            SetStringBuilder(ref magicDefenseText, characteristics.MagicDefense, isFirst, needColor,
                ref needShowMagicDefenseText);
            SetStringBuilder(ref attackSpeedText, characteristics.AttackSpeed, isFirst, needColor,
                ref needShowAttackSpeedText);
            SetStringBuilder(ref speedText, characteristics.Speed, isFirst, needColor, ref needShowSpeedText);
            SetStringBuilder(ref attackRangeText, characteristics.AttackRange, isFirst, needColor,
                ref needShowAttackRangeText);
            isFirst = false;
        }

        _nameText.gameObject.SetActive(true);
        _backgroundImage.SetActive(true);
        if (needShowHealthText) ShowParameter(ref _healthText, ref healthText);
        if (needShowAttackText) ShowParameter(ref _attackText, ref attackText);
        if (needShowMagicAttackText) ShowParameter(ref _magicAttackText, ref magicAttackText);
        if (needShowDefenseText) ShowParameter(ref _defenseText, ref defenseText);
        if (needShowMagicDefenseText) ShowParameter(ref _magicDefenseText, ref magicDefenseText);
        if (needShowAttackSpeedText) ShowParameter(ref _attackSpeedText, ref attackSpeedText);
        if (needShowSpeedText) ShowParameter(ref _speedText, ref speedText);
        if (needShowAttackRangeText) ShowParameter(ref _attackRangeText, ref attackRangeText);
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
    }

    private void SetStringBuilder(ref StringBuilder stringBuilder, float value, bool isFirst, bool needColor,
        ref bool needShow)
    {
        var firstSymbol = isFirst ? "+" : "/";
        stringBuilder.Append(firstSymbol);
        var text = needColor ? $"<color=yellow>{value}</color>" : value.ToString();
        stringBuilder.Append(text);
        needShow = value != 0 || needShow;
    }

    private void ShowParameter(ref TextMeshProUGUI textMeshProUGUI, ref StringBuilder stringBuilder)
    {
        textMeshProUGUI.text = stringBuilder.ToString();
        textMeshProUGUI.gameObject.SetActive(true);
    }
}

public class ImaginaryItem
{
    public ItemData ItemData { get; private set; }
    public int Level { get; private set; }

    public static ImaginaryItem Create(Item item)
    {
        if (item is null)
        {
            return null;
        }

        return new ImaginaryItem
        {
            ItemData = item.ItemData,
            Level = item.Level
        };
    }

    public static ImaginaryItem Create(ItemData itemData, int level)
    {
        if (itemData is null)
        {
            return null;
        }

        return new ImaginaryItem
        {
            ItemData = itemData,
            Level = level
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

        return a.ItemData == b.ItemData && a.Level == b.Level;
    }

    public static bool operator !=(ImaginaryItem imaginaryItem, ImaginaryItem b)
    {
        return !(imaginaryItem == b);
    }

    public static bool operator ==(ImaginaryItem imaginaryItem, Item item)
    {
        if (imaginaryItem is null && item is null)
        {
            return true;
        }

        if (imaginaryItem is null || item is null)
        {
            return false;
        }

        return imaginaryItem.ItemData == item.ItemData && imaginaryItem.Level == item.Level;
    }

    public static bool operator !=(ImaginaryItem imaginaryItem, Item item)
    {
        return !(imaginaryItem == item);
    }

    public static bool operator ==(Item item, ImaginaryItem imaginaryItem)
    {
        return imaginaryItem == item;
    }

    public static bool operator !=(Item item, ImaginaryItem imaginaryItem)
    {
        return !(imaginaryItem == item);
    }
}