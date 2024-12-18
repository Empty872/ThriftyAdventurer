using System;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _arrowProjectilePrefab;
    [SerializeField] private GameObject _sword;
    [SerializeField] private GameObject _bow;
    [SerializeField] private GameObject _arrow;
    private static readonly int IsAiming = Animator.StringToHash("IsAiming");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int SwordAttack = Animator.StringToHash("SwordAttack");
    private static readonly int FistAttack = Animator.StringToHash("FistAttack");

    private void OnEnable()
    {
        if (TryGetComponent(out Player player))
        {
            player.OnStartMoving += Player_OnStartMoving;
            player.OnEndMoving += Player_OnEndMoving;
        }

        if (TryGetComponent(out Attackable attackable))
        {
            attackable.OnWeaponChanged += Attackable_OnWeaponChanged;
            attackable.OnBowAttackStarted += AttackableOnBowAttackStarted;
            attackable.OnBowAttackPerformed += AttackableOnBowAttackPerformed;
            attackable.OnSwordAttackStarted += Attackable_OnSwordAttackStarted;
            attackable.OnFistAttackStarted += Attackable_OnFistAttackStarted;
        }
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

    private void Player_OnEndMoving()
    {
        _animator.SetBool(IsWalking, false);
    }

    private void Player_OnStartMoving()
    {
        _animator.SetBool(IsWalking, true);
    }

    private void AttackableOnBowAttackPerformed(Enemy enemy, Action<Healthable> onHitAffectAction)
    {
        _animator.SetBool(IsAiming, false);
        var arrowTransform = Instantiate(_arrowProjectilePrefab, _arrow.transform.position, _arrow.transform.rotation);
        HideArrow();
        var arrow = arrowTransform.GetComponent<ArrowProjectile>();
        arrow.Setup(enemy, onHitAffectAction);
    }

    private void AttackableOnBowAttackStarted()
    {
        _animator.SetBool(IsAiming, true);
        ShowArrow();
    }

    private void ShowArrow()
    {
        _arrow.SetActive(true);
    }

    private void HideArrow()
    {
        _arrow.SetActive(false);
    }

    private void EquipNothing()
    {
        _sword.SetActive(false);
        _bow.SetActive(false);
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
    }
}