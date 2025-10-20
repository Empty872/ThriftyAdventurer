using UnityEngine;

namespace DefaultNamespace.Battle.Weapons
{
    public class MagicStaff: Weapon
    {
        [SerializeField] private Transform _spellPoint;
        public Transform SpellPoint => _spellPoint;
    }
}