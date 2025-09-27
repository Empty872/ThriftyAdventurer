using System;
using UnityEngine;
using UnityEngine.Serialization;


public class PlayerCharacteristics : Characteristics
{

    private void OnEnable()
    {
        SpecialGridCell.OnAnyItemUpdated += SpecialGridCell_OnAnyItemUpdated;
    }

    private void SpecialGridCell_OnAnyItemUpdated()
    {
        UpdateCharacteristics();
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
        var weaponGridCell = LevelGrid.Instance.MainWeaponGridCell;
        AttackRange = weaponGridCell.Item is null ? _baseAttackRange : 0;
        foreach (var specialGridCell in LevelGrid.Instance.SpecialGridCells)
        {
            var item = specialGridCell.Item;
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