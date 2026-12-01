using System.Collections;
using UnityEngine;

namespace Patterns.Creational.Factory
{
    public class EnemyType4 : MonoBehaviour, IEnemy
    {
        [SerializeField] private float speed = 2f;
        [SerializeField] private float shootSpeed = 2.5f;
        public void Update()
        {
            //transform.Translate(Vector3.left * speed / 60);
        }

        public void Attack()
        {
            Debug.Log("Enemy Type 4 attacks");
            StartCoroutine(attackCoroutine());
        }

        IEnumerator attackCoroutine()
        {
            yield return new WaitForSeconds(shootSpeed);
            ProjectileFactory.Instance.CreatePPattern(PPatternType.CircleBurst, transform.position);
            StartCoroutine(attackCoroutine());
        }

        public void Die() => Destroy(gameObject);
    }
}