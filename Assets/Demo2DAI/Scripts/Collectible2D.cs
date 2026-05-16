using System;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Collectible2D : MonoBehaviour
    {
        private Action collected;

        public void Initialize(Action onCollected)
        {
            collected = onCollected;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            collected?.Invoke();
            Destroy(gameObject);
        }
    }
}
