using System;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Attackable _attackable;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _arrowProjectilePrefab;
    [SerializeField] private Transform _spellProjectilePrefab;
    [SerializeField] private GameObject _sword;
    [SerializeField] private GameObject _bow;
    [SerializeField] private GameObject _arrow;
    [SerializeField] private GameObject _staff;
    [SerializeField] private GameObject _staffPoint;
    private static readonly int IsAiming = Animator.StringToHash("IsAiming");
    private static readonly int IsCasting = Animator.StringToHash("IsCasting");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int SwordAttack = Animator.StringToHash("SwordAttack");
    private static readonly int FistAttack = Animator.StringToHash("FistAttack");
    public event Action OnBowAnimationEnded;
    public event Action OnSwordAnimationHitted;
    public event Action OnFistAnimationHitted;
    public event Action OnSpellAnimationHitted;

    private void OnEnable()
    {
        _unit.OnStartMoving += Unit_OnStartMoving;
        _unit.OnEndMoving += Unit_OnEndMoving;

        _attackable.OnWeaponChanged += Attackable_OnWeaponChanged;
        _attackable.OnBowAttackStarted += Attackable_OnBowAttackStarted;
        _attackable.OnBowAttackPerformed += Attackable_OnBowAttackPerformed;
        _attackable.OnStaffAttackStarted += Attackable_OnStaffAttackStarted;
        _attackable.OnStaffAttackPerformed += Attackable_OnStaffAttackPerformed;
        _attackable.OnSwordAttackStarted += Attackable_OnSwordAttackStarted;
        _attackable.OnFistAttackStarted += Attackable_OnFistAttackStarted;
    }

    private void OnDisable()
    {
        _unit.OnStartMoving -= Unit_OnStartMoving;
        _unit.OnEndMoving -= Unit_OnEndMoving;

        _attackable.OnWeaponChanged -= Attackable_OnWeaponChanged;
        _attackable.OnBowAttackStarted -= Attackable_OnBowAttackStarted;
        _attackable.OnBowAttackPerformed -= Attackable_OnBowAttackPerformed;
        _attackable.OnStaffAttackStarted -= Attackable_OnStaffAttackStarted;
        _attackable.OnStaffAttackPerformed -= Attackable_OnStaffAttackPerformed;
        _attackable.OnSwordAttackStarted -= Attackable_OnSwordAttackStarted;
        _attackable.OnFistAttackStarted -= Attackable_OnFistAttackStarted;
    }

    private void Start()
    {
        EquipNothing();
    }


    private void Attackable_OnStaffAttackPerformed(Healthable healthable, Action<Healthable> onHitAffectAction)
    {
        _animator.SetBool(IsCasting, false);
        if (healthable == null) return;
        var spellTransform =
            Instantiate(_spellProjectilePrefab, _staffPoint.transform.position, _staff.transform.rotation);
        var spellProjectile = spellTransform.GetComponent<Projectile>();
        spellProjectile.Setup(healthable, onHitAffectAction);
    }

    private void Attackable_OnStaffAttackStarted()
    {
        _animator.SetBool(IsCasting, true);
        StartCastingSpell();
    }

    private void Attackable_OnFistAttackStarted()
    {
        _animator.SetTrigger(FistAttack);
    }

    private void Attackable_OnSwordAttackStarted()
    {
        _animator.SetTrigger(SwordAttack);
    }

    private void Attackable_OnWeaponChanged(WeaponType weaponType)
    {
        EquipNothing();
        switch (weaponType)
        {
            case WeaponType.Sword:
                EquipSword();
                break;
            case WeaponType.Bow:
                EquipBow();
                break;
            case WeaponType.Staff:
                EquipStaff();
                break;
            case WeaponType.Fist:
                break;
            case WeaponType.Null:
                throw new Exception("Weapon cannot be null");
            default:
                throw new ArgumentOutOfRangeException(nameof(weaponType), weaponType, null);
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
        _animator.SetBool(IsAiming, false);
        if (healthable == null) return;
        var arrowTransform = Instantiate(_arrowProjectilePrefab, _arrow.transform.position, _arrow.transform.rotation);
        HideArrow();
        var arrow = arrowTransform.GetComponent<Projectile>();
        arrow.Setup(healthable, onHitAffectAction);
    }

    private void Attackable_OnBowAttackStarted()
    {
        _animator.SetBool(IsAiming, true);
        ShowArrow();
    }

    private void ShowArrow()
    {
        _arrow.SetActive(true);
    }

    private void StartCastingSpell()
    {
        // TODO
    }

    private void HideArrow()
    {
        _arrow.SetActive(false);
    }

    private void EquipNothing()
    {
        _sword.SetActive(false);
        _bow.SetActive(false);
        _arrow.SetActive(false);
        _staff.SetActive(false);
    }

    private void EquipSword()
    {
        _sword.SetActive(true);
    }

    private void EquipBow()
    {
        _bow.SetActive(true);
    }

    private void EquipStaff()
    {
        _staff.SetActive(true);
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
}