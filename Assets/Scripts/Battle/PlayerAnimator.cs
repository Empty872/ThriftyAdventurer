using System;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _arrowProjectilePrefab;
    [SerializeField] private GameObject _bow;
    [SerializeField] private GameObject _arrow;
    private static readonly int IsAiming = Animator.StringToHash("IsAiming");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    private void OnEnable()
    {
        if (TryGetComponent(out Player player))
        {
            player.OnAttackStarted += Player_OnAttackStarted;
            player.OnAttackPerformed += Player_OnAttackPerformed;
            player.OnStartMoving += Player_OnStartMoving;
            player.OnEndMoving += Player_OnEndMoving;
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

    private void Player_OnAttackPerformed(Enemy enemy, Action<Healthable> onHitAffectAction)
    {
        _animator.SetBool(IsAiming, false);
        var arrowTransform = Instantiate(_arrowProjectilePrefab, _arrow.transform.position, _arrow.transform.rotation);
        HideArrow();
        var arrow = arrowTransform.GetComponent<ArrowProjectile>();
        arrow.Setup(enemy, onHitAffectAction);
    }

    private void Player_OnAttackStarted()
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
}