using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator _animator;
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int MeleeAttack = Animator.StringToHash("MeleeAttack");

    private void OnEnable()
    {
        if (TryGetComponent(out Enemy enemy))
        {
            enemy.OnStartMoving += Enemy_OnStartMoving;
            enemy.OnEndMoving += Enemy_OnEndMoving;
            enemy.OnAttackStarted += Enemy_OnAttackStarted; 
        }
    }


    private void Enemy_OnStartMoving()
    {
        _animator.SetBool(IsWalking, true);
    }

    private void Enemy_OnEndMoving()
    {
        _animator.SetBool(IsWalking, false);
    }

    private void Enemy_OnAttackStarted()
    {
        _animator.SetTrigger(MeleeAttack);
    }
}