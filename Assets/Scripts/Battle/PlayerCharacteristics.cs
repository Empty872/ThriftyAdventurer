using DefaultNamespace.Battle;
using UnityEngine;

[RequireComponent(typeof(PlayerUnit))]
public class PlayerCharacteristics : Characteristics
{
    private PlayerUnit _playerUnit;

    private void Awake()
    {
        _playerUnit = GetComponent<PlayerUnit>();
    }

    private void OnEnable()
    {
        foreach (var equipmentSlot in _playerUnit.Equipment.EquipmentSlots)
        {
            equipmentSlot.OnItemChanged += EquipmentSlot_OnItemChanged;
        }
    }
    private void OnDisable()
    {
        foreach (var equipmentSlot in _playerUnit.Equipment.EquipmentSlots)
        {
            equipmentSlot.OnItemChanged -= EquipmentSlot_OnItemChanged;
        }
    }

    private void EquipmentSlot_OnItemChanged(EquipmentSlot equipmentSlot, Item oldItem, Item newItem)
    {
        var oldMaxHealth = MaxHealth;

        if (oldItem is not null)
        {
            Attack -= oldItem.Characteristics.Attack;
            MagicAttack -= oldItem.Characteristics.MagicAttack;
            Defense -= oldItem.Characteristics.Defense;
            MagicDefense -= oldItem.Characteristics.MagicDefense;
            AttackSpeed -= oldItem.Characteristics.AttackSpeed;
            Speed -= oldItem.Characteristics.Speed;
            MaxHealth -= oldItem.Characteristics.MaxHealth;
            AttackRange -= oldItem.Characteristics.AttackRange;
            // weaponGridCell.Item is null ? _baseAttackRange : 0;
        }

        if (newItem is not null)
        {
            Attack += newItem.Characteristics.Attack;
            MagicAttack += newItem.Characteristics.MagicAttack;
            Defense += newItem.Characteristics.Defense;
            MagicDefense += newItem.Characteristics.MagicDefense;
            AttackSpeed += newItem.Characteristics.AttackSpeed;
            Speed += newItem.Characteristics.Speed;
            MaxHealth += newItem.Characteristics.MaxHealth;
            AttackRange += newItem.Characteristics.AttackRange;
        }

        var modifier = MaxHealth / oldMaxHealth;
        Health *= modifier;
        InvokeOnChanged();
    }

    protected override void UpdateCharacteristics()
    {
        Attack = _baseAttack;
        MagicAttack = _baseMagicAttack;
        Defense = _baseDefense;
        MagicDefense = _baseDefense;
        AttackSpeed = _baseAttackSpeed;
        Speed = _baseSpeed;
        var oldMaxHealth = MaxHealth;
        MaxHealth = _baseMaxHealth;
        AttackRange = _playerUnit.Equipment.Weapon.Item is null ? _baseAttackRange : 0;
        foreach (var equipmentSlot in _playerUnit.Equipment.EquipmentSlots)
        {
            var item = equipmentSlot.Item;
            if (item is null) continue;
            var characteristics = item.Characteristics;
            Attack += characteristics.Attack;
            MagicAttack += characteristics.MagicAttack;
            Defense += characteristics.Defense;
            AttackSpeed += characteristics.AttackSpeed;
            Speed += characteristics.Speed;
            MaxHealth += characteristics.MaxHealth;
            AttackRange += characteristics.AttackRange;
        }

        var modifier = MaxHealth / oldMaxHealth;
        Health *= modifier;
        InvokeOnChanged();
    }
}