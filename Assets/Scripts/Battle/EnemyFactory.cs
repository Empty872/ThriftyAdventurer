using DefaultNamespace.Battle;
using UnityEngine;

public class EnemyFactory : MonoSingleton<EnemyFactory>
{
    // [SerializeField] private Enemy _enemyPrefab;
    public Enemy Create(Vector3 position, BiomeType biomeType, int cost)
    {
        var enemyPrefab = DataHolder.Instance.GetEnemies(biomeType, cost).GetRandomElement();
        return Instantiate(enemyPrefab, position, Quaternion.identity);
    }

    public Enemy CreateBoss(Vector3 position, BiomeType biomeType, int cost)
    {
        var enemyPrefab = DataHolder.Instance.GetBosses(biomeType, cost).GetRandomElement();
        return Instantiate(enemyPrefab, position, Quaternion.identity);
    }
}