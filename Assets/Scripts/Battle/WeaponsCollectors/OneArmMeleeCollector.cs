using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class OneArmMeleeCollector : WeaponsCollector
{
    [SerializeField] private SerializedDictionary<BaseItemData, GameObject> _weapons;
    [SerializeField] private GameObject _defaultWeapon;
    private GameObject _currentWeapon;



    protected override Dictionary<BaseItemData, GameObject> GetWeapons() => _weapons;

    protected override GameObject GetDefaultWeapon() => _defaultWeapon;
    public override GameObject GetCurrentWeapon()
    {
        if (_currentWeapon is not null)
        {
            return _currentWeapon;
        }

        return _defaultWeapon;
    }

    protected override WeaponType GetWeaponType() => WeaponType.OneArmMelee;
}