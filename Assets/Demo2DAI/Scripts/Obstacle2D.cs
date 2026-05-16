using System;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Obstacle2D : MonoBehaviour
    {
        private Action hitPlayer;

        public void Initialize(Action onHitPlayer)
        {
            hitPlayer = onHitPlayer;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                hitPlayer?.Invoke();
            }
        }
    }
}
