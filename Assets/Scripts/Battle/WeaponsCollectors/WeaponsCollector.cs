using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponsCollector : MonoBehaviour
{
    // [SerializeField] private WeaponType _weaponType;
    // [SerializeField] private SerializedDictionary<ItemData, GameObject> _weapons;
    // [SerializeField] private GameObject _defaultWeapon;
    public BaseItemData CurrentItemData { get; private set; }


    public void HideWeapon()
    {
        foreach (var weapon in GetWeapons().Values)
        {
            weapon.SetActive(false);
        }
        var currentWeapon = GetCurrentWeapon();
        if (currentWeapon is not null)
        {
            currentWeapon.SetActive(false);
        }
    }
    public void ShowDefaultWeapon()
    {
        GetDefaultWeapon().SetActive(true);
    }


    public void ShowWeapon(EquipmentItem item, bool allowShowDefaultWeapon = true)
    {
        // SetCurrentWeapon(item);
        var weapons = GetWeapons();
        CurrentItemData = item.BaseItem.ItemData;
        if (weapons.TryGetValue(CurrentItemData, out var weaponObject))
        {
            weaponObject.SetActive(true);
            return;
        }

        if (!allowShowDefaultWeapon)
        {
            Debug.LogError($"There is no {CurrentItemData} in {weapons}");
        }
        
        ShowDefaultWeapon();
    }

    // private void OnValidate()
    // {
    //     var weapons = GetWeapons();
    //     foreach (var item in weapons.Keys)
    //     {
    //         if (item.WeaponType != GetWeaponType())
    //         {
    //             throw new Exception($"{item} weaponType != {GetWeaponType()}");
    //         }
    //     }
    // }

    protected abstract Dictionary<BaseItemData, GameObject> GetWeapons();
    protected abstract GameObject GetDefaultWeapon();
    public abstract GameObject GetCurrentWeapon();
    protected abstract WeaponType GetWeaponType();
}