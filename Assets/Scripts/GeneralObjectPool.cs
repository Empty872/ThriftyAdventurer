using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class GeneralObjectPool : MonoSingleton<GeneralObjectPool>
{
    [SerializeField] private Projectile _arrowPrefab;
    [SerializeField] private Projectile _fireballPrefab;
    private ObjectPool<Projectile> _arrowObjectPool;
    private ObjectPool<Projectile> _fireballObjectPool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Projectile GetProjectile(ProjectileType type)
    {
        return type switch
        {
            ProjectileType.Arrow => _arrowObjectPool.Get(),
            ProjectileType.Fireball => _fireballObjectPool.Get(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    public void ReleaseProjectileDelayedInvoke(Projectile projectile, float time)
    {
        StartCoroutine(ReleaseProjectileDelayed(projectile, time));
    }

    private IEnumerator ReleaseProjectileDelayed(Projectile projectile, float time)
    {
        projectile.gameObject.SetActive(false);
        yield return new WaitForSeconds(time);
        projectile.ResetVfx();
        ReleaseProjectile(projectile);
    }

    private void ReleaseProjectile(Projectile projectile)
    {
        switch (projectile.ProjectileType)
        {
            case ProjectileType.Arrow:
                _arrowObjectPool.Release(projectile);
                break;
            case ProjectileType.Fireball:
                _fireballObjectPool.Release(projectile);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(projectile.ProjectileType), projectile.ProjectileType,
                    null);
        }
    }

    protected override void Awake()
    {
        base.Awake();
        _arrowObjectPool = new ObjectPool<Projectile>(() => (Projectile)CreateObject(_arrowPrefab),
            OnGetObject, OnReleaseObject, OnDestroyObject);
        _fireballObjectPool = new ObjectPool<Projectile>(() => (Projectile)CreateObject(_fireballPrefab),
            OnGetObject, OnReleaseObject, OnDestroyObject);
    }

    private MonoBehaviour CreateObject(MonoBehaviour prefab)
    {
        var obj = Instantiate(prefab, transform);
        return obj;
    }

    private void OnGetObject(MonoBehaviour projectile)
    {
        projectile.gameObject.SetActive(true);
    }

    private void OnReleaseObject(MonoBehaviour projectile)
    {
        projectile.gameObject.SetActive(false);
    }

    private void OnDestroyObject(MonoBehaviour projectile)
    {
    }
}