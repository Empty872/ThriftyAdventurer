using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public class Attackable : MonoBehaviour
{
    [SerializeField] private UnitAnimator _unitAnimator;
    private Healthable _currentTarget;
    private WeaponType _weaponType = WeaponType.Fist;
    private float _timeToAttack;
    private Unit _unit;

    public event Action<WeaponType> OnWeaponChanged;
    public event Action OnSwordAttackStarted;
    public event Action OnFistAttackStarted;
    public event Action OnStompAttackStarted;
    public event Action OnBowAttackStarted;
    public event Action<Healthable, Action<Healthable>> OnBowAttackPerformed;
    public event Action OnStaffAttackStarted;
    public event Action<Healthable, Action<Healthable>> OnStaffAttackPerformed;
    public event Action OnThrowingAttackStarted;
    public event Action<Healthable, Action<Healthable>> OnThrowingAttackPerformed;


    private void Awake()
    {
        _unit = GetComponent<Unit>();
    }

    private void OnEnable()
    {
        _unitAnimator.OnBowAnimationEnded += UnitAnimator_OnBowAnimationEnded;
        _unitAnimator.OnSwordAnimationHitted += UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnFistAnimationHitted += UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnSpellAnimationHitted += UnitAnimatorOnSpellAnimationHitted;
        _unitAnimator.OnThrowingAnimationHitted += UnitAnimator_OnThrowingAnimationHitted;
        _unitAnimator.OnStompAnimationHitted += UnitAnimator_OnStompAnimationHitted;
    }


    private void OnDisable()
    {
        _unitAnimator.OnBowAnimationEnded -= UnitAnimator_OnBowAnimationEnded;
        _unitAnimator.OnSwordAnimationHitted -= UnitAnimator_OnSwordAnimationHitted;
        _unitAnimator.OnFistAnimationHitted -= UnitAnimator_OnFistAnimationHitted;
        _unitAnimator.OnSpellAnimationHitted -= UnitAnimatorOnSpellAnimationHitted;
        _unitAnimator.OnThrowingAnimationHitted -= UnitAnimator_OnThrowingAnimationHitted;
        _unitAnimator.OnStompAnimationHitted -= UnitAnimator_OnStompAnimationHitted;
    }

    private void UnitAnimator_OnStompAnimationHitted()
    {
        if (_currentTarget is null) return;
        DealPhysicalDamage(_currentTarget);
    }

    private void UnitAnimator_OnThrowingAnimationHitted()
    {
        if (_currentTarget is null) return;
        OnThrowingAttackPerformed?.Invoke(_currentTarget, DealPhysicalDamage);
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
        if (_currentTarget == null)
        {
            return;
        }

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

        StartAttack();
    }

    private void StartAttack()
    {
        switch (_weaponType)
        {
            case WeaponType.OneArmMelee:
                OnSwordAttackStarted?.Invoke();
                break;
            case WeaponType.Bow:
                OnBowAttackStarted?.Invoke();
                break;
            case WeaponType.Staff:
                OnStaffAttackStarted?.Invoke();
                break;
            case WeaponType.Fist:
                OnFistAttackStarted?.Invoke();
                break;
            case WeaponType.Null:
                throw new Exception("Weapon type cannot be null");
            case WeaponType.Throwing:
                OnThrowingAttackStarted?.Invoke();
                break;
            case WeaponType.Stomping:
                OnStompAttackStarted?.Invoke();
                break;
            case WeaponType.Unique:
            default:
                throw new ArgumentOutOfRangeException();
        }

        _timeToAttack = _unit.Characteristics.AttackCooldown;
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
        var damage = isMagic ? _unit.Characteristics.MagicAttack : _unit.Characteristics.Attack;
        var defense = isMagic ? _unit.Characteristics.MagicDefense : _unit.Characteristics.Defense;
        var finalDamage = damage / (1 + defense / 30);
        healthable.TakeDamage(finalDamage);
    }

    public void ChangeWeaponType(WeaponType weaponType)
    {
        _weaponType = weaponType;
        OnWeaponChanged?.Invoke(weaponType);
    }
}