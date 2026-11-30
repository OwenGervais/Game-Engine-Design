using System;
using UnityEngine;

public class Graze : MonoBehaviour
{
    public event Action<Graze> Grazed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy Projectile"))
        {
            Grazed?.Invoke(this);
        }
    }
}