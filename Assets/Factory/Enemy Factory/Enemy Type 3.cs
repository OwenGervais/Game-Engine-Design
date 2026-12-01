using System.Collections;
using UnityEngine;

namespace Patterns.Creational.Factory
{
    public class EnemyType3 : MonoBehaviour, IEnemy
    {
        [SerializeField] private float speed = 2f;
        [SerializeField] private float shootSpeed = 1f;
        public void Update()
        {
            //transform.Translate(Vector3.left * speed / 60);
        }

        public void Attack()
        {
            Debug.Log("Enemy Type 3 attacks");
            StartCoroutine(attackCoroutine());
        }

        IEnumerator attackCoroutine()
        {
            yield return new WaitForSeconds(shootSpeed);
            ProjectileFactory.Instance.CreatePPattern(PPatternType.Burstx3, transform.position);
            StartCoroutine(attackCoroutine());
        }

        public void Die() => Destroy(gameObject);
    }
}