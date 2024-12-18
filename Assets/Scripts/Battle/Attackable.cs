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
    private float _staffAttackDelay;

    public event Action<WeaponType> OnWeaponChanged;
    public event Action OnSwordAttackStarted;
    public event Action OnFistAttackStarted;
    public event Action OnBowAttackStarted;
    public event Action<Enemy, Action<Healthable>> OnBowAttackPerformed;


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

    public void TryAttack(Enemy enemy)
    {
        if (_timeToAttack > 0)
        {
            return;
        }

        StartAttack(enemy);
    }

    private void StartAttack(Enemy enemy)
    {
        var healthable = enemy.GetComponent<Healthable>();
        switch (_weaponType)
        {
            case WeaponType.Sword:
                StartCoroutine(DealDelayedDamage(healthable, _swordAttackDelay));
                OnSwordAttackStarted?.Invoke();
                break;
            case WeaponType.Bow:
                StartCoroutine(PerformBowAttack(enemy));
                OnBowAttackStarted?.Invoke();
                break;
            case WeaponType.Staff:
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

        // OnBowAttackStarted?.Invoke();
        // StartCoroutine(PerformAttack(enemy));
        _timeToAttack = _characteristics.AttackCooldown;
    }

    private IEnumerator DealDelayedDamage(Healthable healthable, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        DealDamage(healthable);
    }

    private IEnumerator PerformBowAttack(Enemy enemy)
    {
        yield return new WaitForSeconds(_bowAttackDelay);
        OnBowAttackPerformed?.Invoke(enemy, DealDamage);
    }

    private void DealDamage(Healthable healthable)
    {
        healthable.TakeDamage(_characteristics.Attack);
    }

    public void ChangeWeaponType(WeaponType weaponType)
    {
        _weaponType = weaponType;
        OnWeaponChanged?.Invoke(weaponType);
    }
}