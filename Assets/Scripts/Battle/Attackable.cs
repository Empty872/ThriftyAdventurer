using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Attackable : MonoBehaviour
{
    private WeaponType _weaponType = WeaponType.Fist;
    private float _timeToAttack;
    private Characteristics _characteristics;
    private float _bowAttackDelay = 2;
    private float _swordAttackDelay = 0.85f;
    private float _fistAttackDelay = 1.25f;
    private float _staffAttackDelay = 1;

    public event Action<WeaponType> OnWeaponChanged;
    public event Action OnSwordAttackStarted;
    public event Action OnFistAttackStarted;
    public event Action OnBowAttackStarted;
    public event Action<Healthable, Action<Healthable>> OnBowAttackPerformed;
    public event Action OnStaffAttackStarted;
    public event Action<Healthable, Action<Healthable>> OnStaffAttackPerformed;


    private void Awake()
    {
        _characteristics = GetComponent<Characteristics>();
    }

    private void Update()
    {
        if (_timeToAttack > 0)
        {
            _timeToAttack -= Time.deltaTime;
        }
    }

    public void TryAttack(Healthable healthable)
    {
        if (_timeToAttack > 0)
        {
            return;
        }

        StartAttack(healthable);
    }

    private void StartAttack(Healthable healthable)
    {
        switch (_weaponType)
        {
            case WeaponType.Sword:
                StartCoroutine(DealDelayedDamage(healthable, _swordAttackDelay));
                OnSwordAttackStarted?.Invoke();
                break;
            case WeaponType.Bow:
                StartCoroutine(PerformBowAttack(healthable));
                OnBowAttackStarted?.Invoke();
                break;
            case WeaponType.Staff:
                StartCoroutine(PerformStaffAttack(healthable));
                OnStaffAttackStarted?.Invoke();
                break;
            case WeaponType.Fist:
                StartCoroutine(DealDelayedDamage(healthable, _fistAttackDelay));
                OnFistAttackStarted?.Invoke();
                break;
            case WeaponType.Null:
                throw new Exception("Weapon type cannot be null");
            default:
                throw new ArgumentOutOfRangeException();
        }

        _timeToAttack = _characteristics.AttackCooldown;
    }

    private IEnumerator DealDelayedDamage(Healthable healthable, float delayTime, bool isMagic = false)
    {
        yield return new WaitForSeconds(delayTime);
        DealDamage(healthable, isMagic);
    }

    private IEnumerator PerformBowAttack(Healthable healthable)
    {
        yield return new WaitForSeconds(_bowAttackDelay);
        OnBowAttackPerformed?.Invoke(healthable, DealPhysicalDamage);
    }

    private IEnumerator PerformStaffAttack(Healthable healthable)
    {
        yield return new WaitForSeconds(_staffAttackDelay);
        OnStaffAttackPerformed?.Invoke(healthable, DealMagicalDamage);
    }

    private void DealPhysicalDamage(Healthable healthable) => DealDamage(healthable);
    private void DealMagicalDamage(Healthable healthable) => DealDamage(healthable, true);

    private void DealDamage(Healthable healthable, bool isMagic = false)
    {
        var damage = isMagic ? _characteristics.MagicAttack : _characteristics.Attack;
        var defense = isMagic ? _characteristics.MagicDefense : _characteristics.Defense;
        var finalDamage = damage / (1 + defense / 30);
        healthable.TakeDamage(finalDamage);
    }

    public void ChangeWeaponType(WeaponType weaponType)
    {
        _weaponType = weaponType;
        OnWeaponChanged?.Invoke(weaponType);
    }
}