using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle.Weapons;
using UnityEngine;

public class BowsCollector : WeaponsCollector
{
    [SerializeField] private SerializedDictionary<BaseItemData, Bow> _weapons;
    [SerializeField] private Bow _defaultWeapon;
    private Bow _currentWeapon;


    protected override Dictionary<BaseItemData, GameObject> GetWeapons() =>
        _weapons.ToDictionary(pair => pair.Key, pair => pair.Value.gameObject);

    protected override GameObject GetDefaultWeapon() => _defaultWeapon.gameObject;

    public override GameObject GetCurrentWeapon() => GetCurrentBow().gameObject;

    protected override WeaponType GetWeaponType() => WeaponType.Bow;
    public Bow GetCurrentBow()
    {
        if (_currentWeapon is not null)
        {
            return _currentWeapon;
        }

        return _defaultWeapon;
    }
}