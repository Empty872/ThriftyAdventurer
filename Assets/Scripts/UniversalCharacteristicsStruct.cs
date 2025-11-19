using System;
using UnityEngine;

namespace DefaultNamespace
{
    [Serializable]
    public struct UniversalCharacteristicsStruct
    {
        public static readonly string HealthName = "Здоровье";
        public static readonly string AttackName = "Атака";
        public static readonly string MagicAttackName = "Маг. атака";
        public static readonly string DefenseName = "Защита";
        public static readonly string MagicDefenseName = "Маг. защита";
        public static readonly string AttackSpeedName = "Скорость атаки";
        public static readonly string SpeedName = "Скорость";
        public static readonly string AttackRangeName = "Дальность атаки";
        public static readonly string EvasionChanceName = "Шанс уклонения";
        public static readonly string CritChanceName = "Крит шанс";
        [SerializeField] private float _maxHealth;
        [SerializeField] private float _attack;
        [SerializeField] private float _magicAttack;
        [SerializeField] private float _defense;
        [SerializeField] private float _magicDefense;
        [SerializeField] private float _attackSpeed;
        [SerializeField] private float _speed;
        [SerializeField] private float _attackRange;
        [SerializeField] private float _evasionChance;
        [SerializeField] private float _critChance;


        public float MaxHealth
        {
            get => _maxHealth;
            set => _maxHealth = value;
        }

        public float Attack => _attack;
        public float MagicAttack => _magicAttack;
        public float Defense => _defense;
        public float MagicDefense => _magicDefense;
        public float AttackSpeed => _attackSpeed;
        public float Speed => _speed;
        public float AttackRange => _attackRange;
        public float EvasionChance => _evasionChance;
        public float CritChance => _critChance;
        // public event Action OnAttackSpeedChanged;


        public static bool operator ==(UniversalCharacteristicsStruct a, UniversalCharacteristicsStruct b)
        {
            return Math.Abs(a.Attack - b.Attack) < 0.0001f &&
                   Math.Abs(a.MagicAttack - b.MagicAttack) < 0.0001f &&
                   Math.Abs(a.Defense - b.Defense) < 0.0001f &&
                   Math.Abs(a.MagicDefense - b.MagicDefense) < 0.0001f &&
                   Math.Abs(a.AttackSpeed - b.AttackSpeed) < 0.0001f &&
                   Math.Abs(a.Speed - b.Speed) < 0.0001f &&
                   Math.Abs(a.MaxHealth - b.MaxHealth) < 0.0001f &&
                   Math.Abs(a.AttackRange - b.AttackRange) < 0.0001f &&
                   Math.Abs(a.EvasionChance - b.EvasionChance) < 0.0001f &&
                   Math.Abs(a.CritChance - b.CritChance) < 0.0001f;
        }

        public static bool operator !=(UniversalCharacteristicsStruct a, UniversalCharacteristicsStruct b)
        {
            return !(a == b);
        }

        public static UniversalCharacteristicsStruct operator +(UniversalCharacteristicsStruct a,
            UniversalCharacteristicsStruct b)
        {
            return new UniversalCharacteristicsStruct
            {
                _attack = a._attack + b._attack,
                _magicAttack = a._magicAttack + b._magicAttack,
                _defense = a._defense + b._defense,
                _magicDefense = a._magicDefense + b._magicDefense,
                _attackSpeed = a.AttackSpeed + b.AttackSpeed,
                _speed = a._speed + b._speed,
                _maxHealth = a._maxHealth + b._maxHealth,
                _attackRange = a._attackRange + b._attackRange,
                _evasionChance = a._evasionChance + b._evasionChance,
                _critChance = a._critChance + b._critChance,
            };
        }

        public static UniversalCharacteristicsStruct operator -(UniversalCharacteristicsStruct a,
            UniversalCharacteristicsStruct b)
        {
            return new UniversalCharacteristicsStruct
            {
                _attack = a._attack - b._attack,
                _magicAttack = a._magicAttack - b._magicAttack,
                _defense = a._defense - b._defense,
                _magicDefense = a._magicDefense - b._magicDefense,
                _attackSpeed = a.AttackSpeed - b.AttackSpeed,
                _speed = a._speed - b._speed,
                _maxHealth = a._maxHealth - b._maxHealth,
                _attackRange = a._attackRange - b._attackRange,
                _evasionChance = a._evasionChance - b._evasionChance,
                _critChance = a._critChance - b._critChance,
            };
        }
    }
}