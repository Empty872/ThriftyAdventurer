using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle.Weapons;
using UnityEngine;

public class MagicStaffsCollector : WeaponsCollector
{
    [SerializeField] private SerializedDictionary<ItemData, MagicStaff> _weapons;
    [SerializeField] private MagicStaff _defaultWeapon;
    private MagicStaff _currentWeapon;


    protected override Dictionary<ItemData, GameObject> GetWeapons() =>
        _weapons.ToDictionary(pair => pair.Key, pair => pair.Value.gameObject);

    protected override GameObject GetDefaultWeapon() => _defaultWeapon.gameObject;

    public override GameObject GetCurrentWeapon()
    {
        if (_currentWeapon is not null)
        {
            return _currentWeapon.gameObject;
        }

        return _defaultWeapon.gameObject;
    }

    protected override WeaponType GetWeaponType() => WeaponType.Bow;
}