using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using DefaultNamespace.Battle;
using Saves;
using UnityEngine;

public class PlayerUnit : Unit
{
    [SerializeField] private UniversalCharacteristicsStruct _startCharacteristicsStruct;
    private List<Enemy> _enemies;
    // private float _interactionRange = 1.5f;
    // private float _closeRange = 0.1f;
    private Sprite _icon;
    private Equipment _equipment;
    public Sprite Icon => _icon;

    public Equipment Equipment => _equipment;
    // public UniversalCharacteristicsStruct StartCharacteristicsStruct => _startCharacteristicsStruct;


    protected override void Awake()
    {
        base.Awake();
        _equipment = new Equipment();
    }

    private void Start()
    {
        Attackable.SetWeaponType(WeaponType.Fist);
    }

    private void OnEnable()
    {
        foreach (var equipmentSlot in _equipment.EquipmentSlots)
        {
            equipmentSlot.OnItemChanged += EquipmentSlot_OnItemChanged;
        }
    }

    private void OnDisable()
    {
        foreach (var equipmentSlot in _equipment.EquipmentSlots)
        {
            equipmentSlot.OnItemChanged -= EquipmentSlot_OnItemChanged;
        }
    }

    private void EquipmentSlot_OnItemChanged(EquipmentSlot equipmentSlot, EquipmentItem oldItem, EquipmentItem newItem)
    {
        ((PlayerUnitCharacteristics)Characteristics).UpdateInfo(oldItem, newItem);
        if (equipmentSlot.EquipmentType is EquipmentType.MainWeapon)
        {
            Attackable.ChangeMainWeapon(newItem);
        }
        else if (equipmentSlot.EquipmentType is EquipmentType.SecondaryWeapon)
        {
            Attackable.ChangeSecondaryWeapon(newItem);
        }
    }

    private Enemy GetNearestEnemy(List<Enemy> enemies)
    {
        var enemy = enemies.OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position)).First();
        return enemy;
    }

    public override void ChangeBehaviorAfterKill()
    {
        StateMachine.ChangeState(StateMachine.UnitIdleState);
    }

    public override Unit GetClosestEnemy()
    {
        var currentStage = GameController.Instance.CurrentStage;
        switch (currentStage)
        {
            case BattleStage battleStage:
                return GetClosestEnemy(battleStage.Enemies.Cast<Unit>().ToList());
            case TreasureStage treasureStage:
                return null;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public override UnitType GetUnitType() => UnitType.Player;

    protected override UnitCharacteristics GetStartCharacteristics() =>
        new PlayerUnitCharacteristics(_startCharacteristicsStruct);

    public void SetIcon(Sprite icon)
    {
        _icon = icon;
    }

    public void ThrowEquipment()
    {
        foreach (var equipmentSlot in Equipment.EquipmentSlots)
        {
            if (equipmentSlot.Item is not null)
            {
                LevelGrid.Instance.TryPlaceItemInPlayerInventory(equipmentSlot.Item.BaseItem);
            }
        }
    }

    public void RestoreSave(PlayerUnitSave playerUnitSave)
    {
        _equipment.RestoreSave(playerUnitSave.equipmentSave);
        // Debug.Log(_equipment.MainWeapon.Item.EquipmentItemData.WeaponType);
        var mainWeaponItem = _equipment.MainWeapon.Item;
        Attackable.ChangeMainWeapon(mainWeaponItem);
        Attackable.ChangeSecondaryWeapon(_equipment.SecondaryWeapon.Item);
        Characteristics.Restore(playerUnitSave.characteristics);
        Characteristics.Health = playerUnitSave.health;
        if (mainWeaponItem is not null)
        {
            StartCoroutine(RestoreWeaponTypeDelayed(mainWeaponItem.EquipmentItemData.WeaponType));
        }
    }

    private IEnumerator RestoreWeaponTypeDelayed(WeaponType weaponType)
    {
        yield return null;
        Attackable.SetWeaponType(weaponType);
    }
}