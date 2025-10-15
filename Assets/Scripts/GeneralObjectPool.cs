using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Pool;

public class GeneralObjectPool : MonoSingleton<GeneralObjectPool>
{
    [SerializeField] private SerializedDictionary<ProjectileType, Projectile> _projetilePrefabs;
    private Dictionary<ProjectileType, ObjectPool<Projectile>> _projetileObjectPools;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Projectile GetProjectile(ProjectileType type)
    {
        if (!_projetileObjectPools.ContainsKey(type))
        {
            if (!_projetilePrefabs.TryGetValue(type, out var prefab))
            {
                throw new KeyNotFoundException($"Add prefab for {type} in {nameof(_projetilePrefabs)} dictionary");
            }

            _projetileObjectPools.Add(type, new ObjectPool<Projectile>(() => (Projectile)CreateObject(prefab),
                OnGetObject, OnReleaseObject, OnDestroyObject));
        }

        return _projetileObjectPools[type].Get();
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
        _projetileObjectPools[projectile.ProjectileType].Release(projectile);
    }

    protected override void Awake()
    {
        base.Awake();
        _projetileObjectPools = new Dictionary<ProjectileType, ObjectPool<Projectile>>();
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