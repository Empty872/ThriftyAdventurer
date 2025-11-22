using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DefaultNamespace.Battle.Weapons;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Attackable _attackable;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _arrowProjectilePrefab;
    [SerializeField] private Transform _spellProjectilePrefab;
    [SerializeField] private OneArmMeleeCollector _oneArmMeleeCollector;
    [SerializeField] private ShieldsCollector _shieldsCollector;
    [SerializeField] private BowsCollector _bowsCollector;
    [SerializeField] private ArrowsCollector _arrowsCollector;
    [SerializeField] private MagicStaffsCollector _magicStaffsCollector;
    [SerializeField] private GameObject _throwingPoint;
    // private static readonly int IsAiming = Animator.StringToHash("IsAiming");
    // private static readonly int IsCasting = Animator.StringToHash("IsCasting");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int BowAttack = Animator.StringToHash("BowAttack");
    private static readonly int StaffAttack = Animator.StringToHash("StaffAttack");
    private static readonly int TwoArmsMeleeAttack = Animator.StringToHash("TwoArmsMeleeAttack");
    private static readonly int OneArmMeleeAttack = Animator.StringToHash("OneArmMeleeAttack");
    private static readonly int FistAttack = Animator.StringToHash("FistAttack");
    private static readonly int StompAttack = Animator.StringToHash("StompAttack");
    private static readonly int ThrowingAttack = Animator.StringToHash("ThrowingAttack");
    private static readonly int AimingBowSpeedMultiplier = Animator.StringToHash("AimingBowSpeedMultiplier");
    private static readonly int CastSpellSpeedMultiplier = Animator.StringToHash("CastSpellSpeedMultiplier");
    private static readonly int ThrowingAttackMultiplier = Animator.StringToHash("ThrowingAttackMultiplier");
    private static readonly int FistAttackSpeedMultiplier = Animator.StringToHash("FistAttackSpeedMultiplier");
    private static readonly int SwordAttackMultiplier = Animator.StringToHash("SwordAttackMultiplier");
    public event Action OnBowAnimationEnded;
    public event Action OnSwordAnimationHitted;
    public event Action OnStompAnimationHitted;
    public event Action OnFistAnimationHitted;
    public event Action OnSpellAnimationHitted;
    public event Action OnThrowingAnimationHitted;
    private Dictionary<AnimationClip, int> _attackAnimationSpeedMultipliers = new();

    private void Awake()
    {
        HideMainWeapon();
        HideSecondaryWeapon();
        foreach (var clip in _animator.runtimeAnimatorController.animationClips)
        {
            switch (clip.name)
            {
                case "ArrowAiming":
                    _attackAnimationSpeedMultipliers.Add(clip, AimingBowSpeedMultiplier);
                    break;
                case "Cast Spell":
                    _attackAnimationSpeedMultipliers.Add(clip, CastSpellSpeedMultiplier);
                    break;
                case "Sword Slash":
                    _attackAnimationSpeedMultipliers.Add(clip, SwordAttackMultiplier);
                    break;
                case "Punch":
                    _attackAnimationSpeedMultipliers.Add(clip, FistAttackSpeedMultiplier);
                    break;
                case "ThrowingAttack":
                    _attackAnimationSpeedMultipliers.Add(clip, ThrowingAttackMultiplier);
                    break;
            }
        }
    }

    private void OnEnable()
    {
        _unit.OnStartMoving += Unit_OnStartMoving;
        _unit.OnEndMoving += Unit_OnEndMoving;
        // Debug.Log("Subscribed");
        _attackable.OnMainWeaponChanged += Attackable_OnMainWeaponChanged;
        _attackable.OnSecondaryWeaponChanged += Attackable_OnSecondaryWeaponChanged;
        _attackable.OnBowAttackStarted += Attackable_OnBowAttackStarted;
        _attackable.OnBowAttackPerformed += Attackable_OnBowAttackPerformed;
        _attackable.OnStaffAttackStarted += Attackable_OnStaffAttackStarted;
        _attackable.OnStaffAttackPerformed += Attackable_OnStaffAttackPerformed;
        _attackable.OnOneArmMeleeAttackStarted += Attackable_OnOneArmMeleeAttackStarted;
        _attackable.OnTwoArmsMeleeAttackStarted += Attackable_OnTwoArmsMeleeAttackStarted;
        _attackable.OnFistAttackStarted += Attackable_OnFistAttackStarted;
        _attackable.OnStompAttackStarted += Attackable_StompAttackStarted;
        _attackable.OnThrowingAttackStarted += Attackable_OnThrowingAttackStarted;
        _attackable.OnThrowingAttackPerformed += Attackable_OnThrowingAttackPerformed;
        _unit.Characteristics.OnChanged += OnCharacteristicsChanged;
    }


    private void OnDisable()
    {
        _unit.OnStartMoving -= Unit_OnStartMoving;
        _unit.OnEndMoving -= Unit_OnEndMoving;

        _attackable.OnMainWeaponChanged -= Attackable_OnMainWeaponChanged;
        _attackable.OnBowAttackStarted -= Attackable_OnBowAttackStarted;
        _attackable.OnBowAttackPerformed -= Attackable_OnBowAttackPerformed;
        _attackable.OnStaffAttackStarted -= Attackable_OnStaffAttackStarted;
        _attackable.OnStaffAttackPerformed -= Attackable_OnStaffAttackPerformed;
        _attackable.OnOneArmMeleeAttackStarted -= Attackable_OnOneArmMeleeAttackStarted;
        _attackable.OnFistAttackStarted -= Attackable_OnFistAttackStarted;
        _attackable.OnStompAttackStarted -= Attackable_StompAttackStarted;
        _attackable.OnThrowingAttackStarted -= Attackable_OnThrowingAttackStarted;
        _attackable.OnThrowingAttackPerformed -= Attackable_OnThrowingAttackPerformed;
    }

    private void OnCharacteristicsChanged()
    {
        var attackCooldown = _unit.Characteristics.AttackCooldown;
        foreach (var pair in _attackAnimationSpeedMultipliers)
        {
            var clip = pair.Key;
            if (clip.length > attackCooldown)
            {
                _animator.SetFloat(pair.Value, clip.length / attackCooldown);
            }
            else
            {
                _animator.SetFloat(pair.Value, 1);
            }
        }
    }


    private void Attackable_OnStaffAttackPerformed(Healthable healthable, Action<Healthable> onHitAffectAction)
    {
        // _animator.SetBool(IsCasting, false);
        if (healthable == null) return;
        var spellProjectile =
            GeneralObjectPool.Instance.GetProjectile(_magicStaffsCollector.CurrentItemData, ProjectileType.Fireball);
        spellProjectile.SetTransform(_magicStaffsCollector.GetCurrentMagicStaff().SpellPoint);
        spellProjectile.Setup(healthable, onHitAffectAction);
    }

    private void Attackable_OnStaffAttackStarted()
    {
        _animator.SetTrigger(StaffAttack);
        StartCastingSpell();
    }

    private void Attackable_OnFistAttackStarted()
    {
        _animator.SetTrigger(FistAttack);
    }

    private void Attackable_StompAttackStarted()
    {
        _animator.SetTrigger(StompAttack);
    }

    private void Attackable_OnThrowingAttackStarted()
    {
        _animator.SetTrigger(ThrowingAttack);
    }

    private void Attackable_OnThrowingAttackPerformed(Healthable healthable, Action<Healthable> onHitAffectAction)
    {
        if (healthable == null) return;
        var spellProjectile = GeneralObjectPool.Instance.GetDefaultProjectile(ProjectileType.Stone);
        spellProjectile.SetTransform(_throwingPoint.transform);
        spellProjectile.Setup(healthable, onHitAffectAction);
    }

    private void Attackable_OnOneArmMeleeAttackStarted()
    {
        _animator.SetTrigger(OneArmMeleeAttack);
    }

    private void Attackable_OnTwoArmsMeleeAttackStarted()
    {
        _animator.SetTrigger(TwoArmsMeleeAttack);
    }

    private void Attackable_OnMainWeaponChanged(EquipmentItem weapon)
    {
        ChangeMainWeapon(weapon);
    }

    private void Attackable_OnSecondaryWeaponChanged(EquipmentItem weapon)
    {
        ChangeSecondaryWeapon(weapon);
    }

    private void ChangeMainWeapon(EquipmentItem weapon)
    {
        HideMainWeapon();

        if (weapon is null || weapon.EquipmentItemData.WeaponType is WeaponType.Unique)
        {
            return;
        }


        switch (weapon.EquipmentItemData.WeaponType)
        {
            case WeaponType.OneArmMelee:
                EquipOneArmMelee(weapon);
                break;
            case WeaponType.TwoArmsMelee:
                EquipOneArmMelee(weapon);
                break;
            case WeaponType.Bow:
                EquipBow(weapon);
                // EquipArrow(weapon);
                break;
            case WeaponType.Staff:
                EquipStaff(weapon);
                break;
            case WeaponType.Fist:
                break;
            case WeaponType.Null:
                throw new Exception("Weapon cannot be null");
            case WeaponType.Throwing:
                break;
            case WeaponType.Stomping:
                break;
            case WeaponType.Unique:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(weapon.EquipmentItemData.WeaponType),
                    weapon.EquipmentItemData.WeaponType,
                    null);
        }
    }

    private void ChangeSecondaryWeapon(EquipmentItem weapon)
    {
        HideSecondaryWeapon();

        if (weapon is null || weapon.EquipmentItemData.WeaponType is WeaponType.Unique)
        {
            return;
        }

        switch (weapon.EquipmentItemData.WeaponType)
        {
            case WeaponType.Shield:
                EquipShield(weapon);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(weapon.EquipmentItemData.WeaponType),
                    weapon.EquipmentItemData.WeaponType,
                    null);
        }
    }

    private void Unit_OnEndMoving()
    {
        _animator.SetBool(IsWalking, false);
    }

    private void Unit_OnStartMoving()
    {
        _animator.SetBool(IsWalking, true);
    }

    private void Attackable_OnBowAttackPerformed(Healthable healthable, Action<Healthable> onHitAffectAction)
    {
        // _animator.SetBool(IsAiming, false);
        if (healthable == null) return;
        var arrowProjectile =
            GeneralObjectPool.Instance.GetProjectile(_bowsCollector.CurrentItemData, ProjectileType.Arrow);
        var arrow = _arrowsCollector.GetCurrentWeapon();
        arrowProjectile.SetTransform(arrow.transform);
        HideArrow();
        arrowProjectile.Setup(healthable, onHitAffectAction);
    }

    private void Attackable_OnBowAttackStarted()
    {
        // _animator.SetBool(IsAiming, true);
        _animator.SetTrigger(BowAttack);
        ShowArrow();
    }


    private void StartCastingSpell()
    {
    }

    private void ShowArrow()
    {
        _arrowsCollector.GetCurrentWeapon().SetActive(true);
        // _arrow.SetActive(false);
    }

    private void HideArrow()
    {
        _arrowsCollector.HideWeapon();
        // _arrow.SetActive(false);
    }

    public void HideMainWeapon()
    {
        if (_oneArmMeleeCollector is not null)
        {
            _oneArmMeleeCollector.HideWeapon();
        }

        if (_bowsCollector is not null)
        {
            _bowsCollector.HideWeapon();
        }

        if (_oneArmMeleeCollector is not null)
        {
            _arrowsCollector.HideWeapon();
        }

        if (_oneArmMeleeCollector is not null)
        {
            _magicStaffsCollector.HideWeapon();
        }
    }

    public void HideSecondaryWeapon()
    {
        if (_arrowsCollector is not null)
        {
            _arrowsCollector.HideWeapon();
        }

        if (_shieldsCollector is not null)
        {
            _shieldsCollector.HideWeapon();
        }
    }

    private void EquipOneArmMelee(EquipmentItem weapon)
    {
        _oneArmMeleeCollector.ShowWeapon(weapon);
        // _sword.SetActive(true);
    }

    private void EquipBow(EquipmentItem weapon)
    {
        _bowsCollector.ShowWeapon(weapon);
        // _bow.SetActive(true);
    }

    private void EquipStaff(EquipmentItem weapon)
    {
        _magicStaffsCollector.ShowWeapon(weapon);
        // _staff.SetActive(true);
    }

    private void EquipArrow(EquipmentItem weapon)
    {
        _arrowsCollector.ShowWeapon(weapon);
    }

    private void EquipShield(EquipmentItem weapon)
    {
        _shieldsCollector.ShowWeapon(weapon);
    }

    public void ShowDefaultWeapon(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.OneArmMelee:
                _oneArmMeleeCollector?.ShowDefaultWeapon();
                break;
            case WeaponType.Bow:
                _bowsCollector?.ShowDefaultWeapon();
                break;
            case WeaponType.Staff:
                _magicStaffsCollector?.ShowDefaultWeapon();
                break;
            case WeaponType.Fist:
                break;
            case WeaponType.Throwing:
                break;
            case WeaponType.Stomping:
                break;
            case WeaponType.Null:
                break;
            case WeaponType.Unique:
                break;
            case WeaponType.Shield:
                _shieldsCollector?.ShowDefaultWeapon();
                break;
            case WeaponType.TwoArmsMelee:
                _oneArmMeleeCollector?.ShowDefaultWeapon();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(weaponType), weaponType, null);
        }
    }

    public void ShowDefaultShield()
    {
        _shieldsCollector?.ShowDefaultWeapon();
    }

    public void OnBowAnimationEndedInvoke()
    {
        OnBowAnimationEnded?.Invoke();
    }

    public void OnSwordAnimationHittedInvoke()
    {
        OnSwordAnimationHitted?.Invoke();
    }

    public void OnFistAnimationHittedInvoke()
    {
        OnFistAnimationHitted?.Invoke();
    }

    public void OnSpellAnimationHittedInvoke()
    {
        OnSpellAnimationHitted?.Invoke();
    }

    public void OnStompAnimationHittedInvoke()
    {
        OnStompAnimationHitted?.Invoke();
    }

    public void OnThrowingAnimationHittedInvoke()
    {
        OnThrowingAnimationHitted?.Invoke();
    }
}