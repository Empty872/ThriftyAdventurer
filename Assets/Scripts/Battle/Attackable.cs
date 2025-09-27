using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Characteristics))]
public class Attackable : MonoBehaviour
{
    [SerializeField] private UnitAnimator _unitAnimator;
    private Healthable _currentTarget;
    private WeaponType _weaponType = WeaponType.Fist;
    private float _timeToAttack;
    private Characteristics _characteristics;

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

    private void OnEnable()
    {
        _unitAnimator.OnBowAnimationEnded += UnitAnimator_OnBowAnimationEnded;
        _unitAnimator.OnSwordAnimationHitted += UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnFistAnimationHitted += UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnSpellAnimationHitted += UnitAnimatorOnSpellAnimationHitted;
    }

    private void OnDisable()
    {
        _unitAnimator.OnBowAnimationEnded -= UnitAnimator_OnBowAnimationEnded;
        _unitAnimator.OnSwordAnimationHitted -= UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnFistAnimationHitted -= UnitAnimator_OnFistAnimationHitted;
        _unitAnimator.OnSpellAnimationHitted -= UnitAnimatorOnSpellAnimationHitted;
    }

    private void UnitAnimatorOnSpellAnimationHitted()
    {
        if (_currentTarget is null) return;
        OnStaffAttackPerformed?.Invoke(_currentTarget, DealMagicalDamage);
    }

    private void UnitAnimator_OnFistAnimationHitted()
    {
        if (_currentTarget is null) return;
        DealPhysicalDamage(_currentTarget);
    }

    private void UnitAnimator_OnSwordAnimationHitted()
    {
        if (_currentTarget is null) return;
        DealPhysicalDamage(_currentTarget);
    }

    private void UnitAnimator_OnBowAnimationEnded()
    {
        if (_currentTarget is null) return;
        OnBowAttackPerformed?.Invoke(_currentTarget, DealPhysicalDamage);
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
        _currentTarget = healthable;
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
                // StartCoroutine(DealDelayedDamage(healthable, _swordAttackDelay));
                OnSwordAttackStarted?.Invoke();
                _timeToAttack = _characteristics.AttackCooldown;
                break;
            case WeaponType.Bow:
                // StartCoroutine(PerformBowAttack(healthable));
                OnBowAttackStarted?.Invoke();
                _timeToAttack = _characteristics.AttackCooldown;
                break;
            case WeaponType.Staff:
                // StartCoroutine(PerformStaffAttack(healthable));
                OnStaffAttackStarted?.Invoke();
                _timeToAttack = _characteristics.AttackCooldown;
                break;
            case WeaponType.Fist:
                // StartCoroutine(DealDelayedDamage(healthable, _fistAttackDelay));
                OnFistAttackStarted?.Invoke();
                _timeToAttack = _characteristics.AttackCooldown;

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