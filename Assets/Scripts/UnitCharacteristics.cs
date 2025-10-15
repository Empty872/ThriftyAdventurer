using System;
using UnityEngine;

namespace DefaultNamespace
{
    [Serializable]
    public class UnitCharacteristics
    {
        [SerializeField] protected UniversalCharacteristicsStruct _universalCharacteristicsStruct;
        private float _health;

        private const float ATTACK_COOLDOWN_DIVIDEND = 30f;
        public event Action OnChanged;
        public event Action<float, float> OnHealthChanged;
        public event Action<float, float> OnMaxHealthChanged;
        public float Health
        {
            get => _health;
            set
            {
                _health = value;
                OnHealthChanged?.Invoke(_health, MaxHealth);
            }
        }

        public float MaxHealth
        {
            get => _universalCharacteristicsStruct.MaxHealth;
            set
            {
                var oldMaxHealth = _universalCharacteristicsStruct.MaxHealth;
                _universalCharacteristicsStruct.MaxHealth = value;
                OnMaxHealthChanged?.Invoke(oldMaxHealth, MaxHealth);
            }
        }

        public float Attack => _universalCharacteristicsStruct.Attack;
        public float MagicAttack => _universalCharacteristicsStruct.MagicAttack;
        public float Defense => _universalCharacteristicsStruct.Defense;
        public float MagicDefense => _universalCharacteristicsStruct.MagicDefense;
        public float AttackSpeed => _universalCharacteristicsStruct.AttackSpeed;
        public float Speed => _universalCharacteristicsStruct.Speed;
        public float AttackRange => _universalCharacteristicsStruct.AttackRange;
        public float AttackCooldown => ATTACK_COOLDOWN_DIVIDEND / AttackSpeed;
        public void InvokeOnChanged()
        {
            OnChanged?.Invoke();
        }
        public UnitCharacteristics(UniversalCharacteristicsStruct universalCharacteristicsStruct)
        {
            _universalCharacteristicsStruct = universalCharacteristicsStruct;
            Health = MaxHealth;
        }
    }
}