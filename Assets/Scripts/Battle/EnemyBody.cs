using UnityEngine;

public class EnemyBody : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Enemy _enemy;
    public Enemy Enemy => _enemy;
}