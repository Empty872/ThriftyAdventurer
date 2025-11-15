using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Pool;

public class GeneralObjectPool : MonoSingleton<GeneralObjectPool>
{
    [SerializeField] private SerializedDictionary<ProjectileType, Projectile> _defaultProjectilePrefabs;
    [SerializeField] private SerializedDictionary<BaseItemData, Projectile> _projectilePrefabs;
    private Dictionary<ProjectileType, ObjectPool<Projectile>> _defaultProjectileObjectPools;
    private Dictionary<BaseItemData, ObjectPool<Projectile>> _projectileObjectPools;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Projectile GetDefaultProjectile(ProjectileType type)
    {
        if (!_defaultProjectileObjectPools.ContainsKey(type))
        {
            if (!_defaultProjectilePrefabs.TryGetValue(type, out var prefab))
            {
                throw new KeyNotFoundException(
                    $"Add prefab for {type} in {nameof(_defaultProjectilePrefabs)} dictionary");
            }

            _defaultProjectileObjectPools.Add(type, new ObjectPool<Projectile>(() => (Projectile)CreateObject(prefab),
                OnGetObject, OnReleaseObject, OnDestroyObject));
        }

        return _defaultProjectileObjectPools[type].Get();
    }

    public Projectile GetProjectile(BaseItemData itemData, ProjectileType defaultProjectileType)
    {
        if (itemData is null)
        {
            return GetDefaultProjectile(defaultProjectileType);
        }

        if (!_projectileObjectPools.ContainsKey(itemData))
        {
            if (!_projectilePrefabs.TryGetValue(itemData, out var prefab))
            {
                return GetDefaultProjectile(defaultProjectileType);
            }

            _projectileObjectPools.Add(itemData, new ObjectPool<Projectile>(() => CreateProjectile(itemData, prefab),
                OnGetObject, OnReleaseObject, OnDestroyObject));
        }

        return _projectileObjectPools[itemData].Get();
    }

    public void ReleaseProjectileDelayedInvoke(Projectile projectile, float time)
    {
        if (projectile.readyToBeReleased)
        {
            return;
        }

        projectile.readyToBeReleased = true;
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
        if (projectile.ItemData is not null)
        {
            _projectileObjectPools[projectile.ItemData].Release(projectile);
        }
        else
        {
            _defaultProjectileObjectPools[projectile.ProjectileType].Release(projectile);
        }

        projectile.readyToBeReleased = false;
    }

    protected override void Awake()
    {
        base.Awake();
        _defaultProjectileObjectPools = new Dictionary<ProjectileType, ObjectPool<Projectile>>();
        _projectileObjectPools = new Dictionary<BaseItemData, ObjectPool<Projectile>>();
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

    private Projectile CreateProjectile(BaseItemData itemData, Projectile prefab)
    {
        var obj = Instantiate(prefab, transform);
        obj.SetItemData(itemData);
        return obj;
    }
}