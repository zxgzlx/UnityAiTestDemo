using System;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Pickup2D : MonoBehaviour
    {
        private PickupType2D type;
        private Transform player;
        private Func<bool> magnetActive;
        private Func<float> magnetRadius;
        private Action<Pickup2D> collected;
        private bool isCollected;
        private float springCooldown;

        public PickupType2D Type => type;

        public void Initialize(
            PickupType2D pickupType,
            Transform playerTransform,
            Func<bool> isMagnetActive,
            Func<float> getMagnetRadius,
            Action<Pickup2D> onCollected)
        {
            type = pickupType;
            player = playerTransform;
            magnetActive = isMagnetActive;
            magnetRadius = getMagnetRadius;
            collected = onCollected;
        }

        private void Update()
        {
            if (springCooldown > 0f)
            {
                springCooldown -= Time.deltaTime;
            }

            if (type != PickupType2D.Coin || isCollected || player == null || magnetActive == null || !magnetActive())
            {
                return;
            }

            var distance = Vector2.Distance(transform.position, player.position);
            if (distance <= magnetRadius())
            {
                transform.position = Vector3.MoveTowards(transform.position, player.position + Vector3.up * 0.35f, 12f * Time.deltaTime);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || isCollected)
            {
                return;
            }

            if (type == PickupType2D.Spring)
            {
                if (springCooldown <= 0f && other.TryGetComponent<PlayerController2D>(out var playerController))
                {
                    springCooldown = 0.35f;
                    playerController.Bounce(18f);
                }

                return;
            }

            isCollected = true;
            collected?.Invoke(this);
        }
    }
}
