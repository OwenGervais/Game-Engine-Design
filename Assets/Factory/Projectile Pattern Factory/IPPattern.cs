using UnityEngine;

namespace Patterns.Creational.Factory
{
    public interface IPPattern
    {
        void Fire(float baseAngleDegrees);
        void Die();
    }
}