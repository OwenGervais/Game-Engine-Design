using UnityEngine;

namespace Patterns.Creational.Factory
{
    public class Burstx3 : MonoBehaviour, IPPattern
    {
        [SerializeField] private float[] _fanSpeeds = { 3f, 6f, 10f };
        [SerializeField] private int _projectilesPerFan = 3;
        [SerializeField] private float _fanArcDegrees = 30f;
        [SerializeField] private float _projectileLifetime = 8f;

        //FOR DEMONSTRATION DELETE LATER
        [SerializeField] private Projectile prefab;

        [SerializeField] private Transform _target;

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


            float aimAngle = 0f;
            if (_target != null)
            {
                Vector2 toTarget = (Vector2)_target.position - origin;
                aimAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            }

            for (int fan = 0; fan < _fanSpeeds.Length; fan++)
            {
                for (int i = 0; i < _projectilesPerFan; i++)
                {
                    float t = _projectilesPerFan == 1 ? 0.5f : i / (float)(_projectilesPerFan - 1);
                    float angle = aimAngle - _fanArcDegrees / 2f + t * _fanArcDegrees;


                    //FOR DEMONSTRATION DELETE LATER
                    //Projectile p = Instantiate(prefab, origin, Quaternion.Euler(0f, 0f, angle));
                    
                    
                    Projectile p = ObjectPooler.DequeueObject<Projectile>("Bullet");

                    p.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
                    p.gameObject.SetActive(true);
                    p.Initialize(_fanSpeeds[fan], _projectileLifetime, origin);
                }
            }

            Die();
        }

        public void Die() => Destroy(gameObject);
    }
}