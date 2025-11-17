using System;
using System.Linq;
using DefaultNamespace;
using UnityEngine;

public class Enemy : Unit
{
    [SerializeField] private EnemyData _enemyData;
    [SerializeField] private UnitAnimator _unitAnimator;
    public event Action<Enemy> OnDied;
    public static event Action<Enemy> OnAnyEnemyDied;

    private void OnEnable()
    {
        Healthable.OnDied += Healthable_OnDied;
    }

    private void Start()
    {
        Attackable.SetWeaponType(_enemyData.WeaponType);
        _unitAnimator.ShowDefaultWeapon(_enemyData.WeaponType);
        if (_enemyData.ShowShield)
        {
            _unitAnimator.ShowDefaultShield();
        }
    }

    private void Healthable_OnDied()
    {
        SpawnLoot();
        OnDied?.Invoke(this);
        OnAnyEnemyDied?.Invoke(this);
    }

    public override void ChangeBehaviorAfterKill()
    {
        Debug.Log("You have been defeated");
    }

    public override Unit GetClosestEnemy()
    {
        return GetClosestEnemy(PlayerUnitsController.Instance.PlayerUnits.Where(unit => unit != null).Cast<Unit>()
            .ToList());
    }

    public void Activate()
    {
        StateMachine.Initialize(UnitClosestEnemyDynamicMoveState.DefaultCreate(this));
    }

    public override UnitType GetUnitType() => UnitType.Enemy;

    protected override UnitCharacteristics GetStartCharacteristics() => new(_enemyData.CharacteristicsStruct);

    private void SpawnLoot()
    {
        var moneyForDeath = UnityEngine.Random.Range(_enemyData.MinMoney, _enemyData.MaxMoney + 1);
        MoneySystem.Instance.Money += moneyForDeath;
        var lootCount = _enemyData.LootData.LootCountChances.GetRandomElement();
        var itemsForSpawn =
            _enemyData.LootData.ItemsChances.GetRandomElements(lootCount, !_enemyData.LootData.CanLootSame);
        foreach (var item in itemsForSpawn)
        {
            LevelGrid.Instance.LocationInventoryGridSystem.TrySpawnItem(item.GetUniversalItem());
            // PlaceItem(
            // LevelGrid.Instance.LocationInventoryGridSystem.PlaceItem(
            //     ItemFactory.Instance.Create(item.GetUniversalItem()));
        }
    }
}