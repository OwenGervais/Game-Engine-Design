using UnityEngine;

namespace Patterns.Creational.Factory
{
    public class CircleBurst : MonoBehaviour, IPPattern
    {
        [SerializeField] private int _projectilesPerBurst = 3;
        [SerializeField] private float _projectileLifetime = 8f;
        [SerializeField] private float _projectileSpeed = 8f;

        [SerializeField] private Transform _target;
        [SerializeField] private bool _doTargetPlayer;

        private void Awake()
        {
            if (_target == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null) _target = player.transform;
            }
        }

        public void Fire()
        {
            Vector2 origin = transform.position;

            float singlerotation = 360f / _projectilesPerBurst;

            float aimAngle = 0f;

            if (_target != null && _doTargetPlayer)
            {
                Vector2 toTarget = (Vector2)_target.position - origin;

                aimAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            }
            
            else aimAngle = -90f;

            for (int i = 0; i < _projectilesPerBurst; i++)
            {
                float angle = aimAngle - singlerotation * i;

                Projectile p = ObjectPooler.DequeueObject<Projectile>("Bullet");
                p.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
                p.gameObject.SetActive(true);
                p.Initialize(_projectileSpeed, _projectileLifetime, origin);
            }

            Die();
        }

        public void Die() => Destroy(gameObject);
    }
}