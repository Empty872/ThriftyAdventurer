using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using UnityEngine;

// [RequireComponent(typeof(Healthable))]
// [RequireComponent(typeof(Attackable))]
public abstract class Unit : MonoBehaviour
{
    public UnitStateMachine StateMachine { get; private set; }
    public UnitCharacteristics Characteristics { get; protected set; }
    public event Action OnStartMoving;
    public event Action OnEndMoving;
    private float _rotationSpeed = 10f;
    public Healthable Healthable { get; private set; }
    public Attackable Attackable { get; private set; }

    protected virtual void Awake()
    {
        StateMachine = new UnitStateMachine(this);
        StateMachine.Initialize(StateMachine.UnitIdleState);
        Healthable = GetComponent<Healthable>();
        Attackable = GetComponent<Attackable>();
        Characteristics = GetStartCharacteristics();
    }

    private void Update()
    {
        StateMachine.CurrentState.Update();
    }

    public void RotateToTarget(Vector3 targetPosition)
    {
        var moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, _rotationSpeed * Time.deltaTime);
    }

    public void StartMove()
    {
        OnStartMoving?.Invoke();
    }

    public void EndMove()
    {
        OnEndMoving?.Invoke();
    }

    public abstract void ChangeBehaviorAfterKill();

    public Unit GetClosestEnemy(List<Unit> enemies)
    {
        if (enemies.Count == 0)
        {
            return null;
        }

        var closestEnemy = enemies.First();
        var closestDistance = Vector3.Distance(transform.position, closestEnemy.transform.position);
        foreach (var enemy in enemies)
        {
            var distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    public abstract Unit GetClosestEnemy();
    public abstract UnitType GetUnitType();
    protected abstract UnitCharacteristics GetStartCharacteristics();
}

public enum UnitType
{
    Player,
    Enemy
}