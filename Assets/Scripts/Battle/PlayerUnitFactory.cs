using UnityEngine;

namespace DefaultNamespace.Battle
{
    public class PlayerUnitFactory : MonoSingleton<PlayerUnitFactory>
    {
        [SerializeField] private PlayerUnit _playerUnit;
        public PlayerUnit PlayerUnit => _playerUnit;

        public PlayerUnit Create()
        {
            return Instantiate(_playerUnit);
        }
    }
}