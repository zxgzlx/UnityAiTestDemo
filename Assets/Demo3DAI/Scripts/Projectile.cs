using UnityEngine;

namespace TestDemo.Demo3DAI
{
    public sealed class Projectile : MonoBehaviour
    {
        private const float Radius = 0.12f;

        private Team ownerTeam;
        private float damage;
        private float speed;
        private float destroyAt;
        private Vector3 direction;

        public void Initialize(Team sourceTeam, float projectileDamage, float projectileSpeed, float lifetime, Vector3 fireDirection)
        {
            ownerTeam = sourceTeam;
            damage = projectileDamage;
            speed = projectileSpeed;
            direction = fireDirection.sqrMagnitude > 0.001f ? fireDirection.normalized : transform.forward.normalized;
            destroyAt = Time.time + lifetime;
        }

        private void Update()
        {
            if (Time.time >= destroyAt)
            {
                Destroy(gameObject);
                return;
            }

            MoveAndHit();
        }

        private void MoveAndHit()
        {
            var distance = speed * Time.deltaTime;
            var origin = transform.position;
            var hits = Physics.SphereCastAll(origin, Radius, direction, distance, ~0, QueryTriggerInteraction.Ignore);

            if (hits.Length > 0)
            {
                System.Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

                foreach (var hit in hits)
                {
                    if (ResolveHit(hit.collider, hit.point))
                    {
                        return;
                    }
                }
            }

            transform.position = origin + direction * distance;
        }

        private bool ResolveHit(Collider other, Vector3 hitPoint)
        {
            var health = other.GetComponentInParent<Health>();
            if (health != null)
            {
                if (health.Team == ownerTeam)
                {
                    return false;
                }

                health.TakeDamage(damage, ownerTeam);
                DamagePopup.Spawn(hitPoint + Vector3.up * 0.4f, damage, ownerTeam == Team.Player);
                Destroy(gameObject);
                return true;
            }

            if (!other.isTrigger)
            {
                Destroy(gameObject);
                return true;
            }

            return false;
        }
    }
}
