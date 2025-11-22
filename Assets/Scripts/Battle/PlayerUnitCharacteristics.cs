using DefaultNamespace;

public class PlayerUnitCharacteristics : UnitCharacteristics
{
    private PlayerUnit _playerUnit;

    public void UpdateInfo(EquipmentItem oldItem, EquipmentItem newItem)
    {
        var oldMaxHealth = MaxHealth;

        if (oldItem is not null)
        {
            _universalCharacteristicsStruct -= oldItem.Characteristics.CharacteristicsStruct;
        }

        if (newItem is not null)
        {
            _universalCharacteristicsStruct += newItem.Characteristics.CharacteristicsStruct;
        }

        var modifier = MaxHealth / oldMaxHealth;
        Health *= modifier;
        InvokeOnChanged();
    }

    public void UpdateInfoLevelUp(UniversalCharacteristicsStruct oldCharacteristics,
        UniversalCharacteristicsStruct newCharacteristics)
    {
        var oldMaxHealth = MaxHealth;

        _universalCharacteristicsStruct -= oldCharacteristics;
        _universalCharacteristicsStruct += newCharacteristics;

        var healthChange = MaxHealth - oldMaxHealth;
        Health += healthChange;
        InvokeOnChanged();
    }

    public PlayerUnitCharacteristics(UniversalCharacteristicsStruct universalCharacteristicsStruct) : base(
        universalCharacteristicsStruct)
    {
    }


}