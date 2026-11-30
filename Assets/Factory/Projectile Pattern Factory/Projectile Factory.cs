using UnityEngine;

namespace Patterns.Creational.Factory
{
    public enum PPatternType
    {
        Burstx3,
        CircleBurst
    }

    public class ProjectileFactory : MonoBehaviour
    {
        public static ProjectileFactory Instance { get; private set; }

        [SerializeField] private GameObject _burstx3;
        [SerializeField] private GameObject _circleBurst;

        [SerializeField] private Projectile _bulletPrefab;
        [SerializeField] private int _bulletPoolSize = 100;

        private void Awake()
        {
            Instance = this;

            if (!ObjectPooler.poolDictionary.ContainsKey("Bullet"))
                ObjectPooler.SetupPool(_bulletPrefab, _bulletPoolSize, "Bullet");
        }

        public IPPattern CreatePPattern(PPatternType type, Vector3 position, float baseAngleDegrees = 0f)
        {
            GameObject prefab = type switch
            {
                PPatternType.Burstx3 => _burstx3,
                PPatternType.CircleBurst => _circleBurst,
                _ => throw new System.ArgumentException($"Unknown type: {type}")
            };

            var instance = Instantiate(prefab, position, Quaternion.identity);
            var pattern = instance.GetComponent<IPPattern>();
            pattern.Fire(baseAngleDegrees);
            return pattern;
        }
    }
}