using System;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Hazard2D : MonoBehaviour
    {
        private Action hitPlayer;
        private bool rotates;

        public void Initialize(Action onHitPlayer, bool rotate)
        {
            hitPlayer = onHitPlayer;
            rotates = rotate;
        }

        private void Update()
        {
            if (rotates)
            {
                transform.Rotate(0f, 0f, -420f * Time.deltaTime);
            }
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
