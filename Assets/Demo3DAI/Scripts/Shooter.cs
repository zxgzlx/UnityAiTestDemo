using UnityEngine;

namespace TestDemo.Demo3DAI
{
    public sealed class Shooter : MonoBehaviour
    {
        private Team team;
        private Transform muzzle;
        private Material bulletMaterial;
        private float bulletSpeed;
        private float fireCooldown;
        private float damage;
        private float nextFireTime;

        public void Initialize(Team ownerTeam, Transform firePoint, Material projectileMaterial, float speed, float cooldown, float projectileDamage)
        {
            team = ownerTeam;
            muzzle = firePoint;
            bulletMaterial = projectileMaterial;
            bulletSpeed = speed;
            fireCooldown = cooldown;
            damage = projectileDamage;
        }

        public void TryShoot()
        {
            TryShootAt(muzzle == null ? transform.position + transform.forward * 30f : muzzle.position + muzzle.forward * 30f);
        }

        public void TryShootAt(Vector3 targetPoint)
        {
            if (muzzle == null || Time.time < nextFireTime)
            {
                return;
            }

            nextFireTime = Time.time + fireCooldown;
            AimAt(targetPoint);

            var projectileObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectileObject.name = team == Team.Player ? "Player Bullet" : "Enemy Bullet";
            projectileObject.transform.position = muzzle.position;
            projectileObject.transform.rotation = muzzle.rotation;
            projectileObject.transform.localScale = Vector3.one * 0.22f;
            projectileObject.GetComponent<Renderer>().sharedMaterial = bulletMaterial;

            var collider = projectileObject.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            var projectile = projectileObject.AddComponent<Projectile>();
            projectile.Initialize(team, damage, bulletSpeed, 3.5f, muzzle.forward);
        }

        public void AimAt(Vector3 targetPoint)
        {
            if (muzzle == null)
            {
                return;
            }

            var direction = targetPoint - muzzle.position;
            if (direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            muzzle.parent.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}
