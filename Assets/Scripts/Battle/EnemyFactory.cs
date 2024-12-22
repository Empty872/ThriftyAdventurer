using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : MonoSingleton<EnemyFactory>
{
    // [SerializeField] private Enemy _enemyPrefab;
    public Enemy Create(Vector3 position, int cost)
    {
        var enemyPrefab = DataHolder.Instance.GetEnemies(cost).GetRandomElement();
        return Instantiate(enemyPrefab, position, Quaternion.identity);
    }
}