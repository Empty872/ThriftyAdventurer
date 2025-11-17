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

    public event Action<EquipmentItem> OnMainWeaponChanged;
    public event Action<EquipmentItem> OnSecondaryWeaponChanged;
    public event Action OnOneArmMeleeAttackStarted;
    public event Action OnTwoArmsMeleeAttackStarted;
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
        _unitAnimator.OnFistAnimationHitted += UnitAnimator_OnFistAnimationHitted;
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

    public void SetWeaponType(WeaponType weaponType)
    {
        _weaponType = weaponType;
    }

    private void UnitAnimator_OnStompAnimationHitted()
    {
        if (_currentTarget == null)
        {
            return;
        }

        DealPhysicalDamage(_currentTarget);
    }

    private void UnitAnimator_OnThrowingAnimationHitted()
    {
        if (_currentTarget == null)
        {
            return;
        }

        OnThrowingAttackPerformed?.Invoke(_currentTarget, DealPhysicalDamage);
    }

    private void UnitAnimatorOnSpellAnimationHitted()
    {
        if (_currentTarget == null)
        {
            return;
        }

        OnStaffAttackPerformed?.Invoke(_currentTarget, DealMagicalDamage);
    }

    private void UnitAnimator_OnFistAnimationHitted()
    {
        if (_currentTarget == null)
        {
            return;
        }

        DealPhysicalDamage(_currentTarget);
    }

    private void UnitAnimator_OnSwordAnimationHitted()
    {
        if (_currentTarget == null || Vector3.Distance(_unit.transform.position, _currentTarget.transform.position) >
            _unit.Characteristics.AttackRange)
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
                OnOneArmMeleeAttackStarted?.Invoke();
                break;
            case WeaponType.TwoArmsMelee:
                OnTwoArmsMeleeAttackStarted?.Invoke();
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
        var isCrit = UnityEngine.Random.Range(0, 1f) < _unit.Characteristics.CritChance / 100;
        var finalDamage = isCrit ? damage * 2 : damage;
        healthable.TakeDamage(finalDamage, isMagic);
    }

    public void ChangeMainWeapon(EquipmentItem weapon)
    {
        if (weapon is not null && weapon.EquipmentItemData.EquipmentType is not EquipmentType.MainWeapon)
        {
            throw new Exception($"{weapon} must be {EquipmentType.MainWeapon}");
        }

        _weaponType = weapon is null ? WeaponType.Fist : weapon.EquipmentItemData.WeaponType;
        OnMainWeaponChanged?.Invoke(weapon);
    }

    public void ChangeSecondaryWeapon(EquipmentItem weapon)
    {
        if (weapon is not null && weapon.EquipmentItemData.EquipmentType is not EquipmentType.SecondaryWeapon)
        {
            throw new Exception($"{weapon} must be {EquipmentType.SecondaryWeapon}");
        }

        OnSecondaryWeaponChanged?.Invoke(weapon);
    }
}