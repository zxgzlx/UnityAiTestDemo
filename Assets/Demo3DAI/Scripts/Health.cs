using System;
using UnityEngine;

namespace TestDemo.Demo3DAI
{
    public sealed class Health : MonoBehaviour
    {
        public event Action<Health> Changed;
        public event Action<Health, float> Damaged;
        public event Action<Health> Died;

        public Team Team { get; private set; }
        public float Current { get; private set; }
        public float Max { get; private set; }
        public bool IsDead => Current <= 0f;
        public float Normalized => Max <= 0f ? 0f : Current / Max;

        public void Initialize(Team team, float maxHealth)
        {
            Team = team;
            Max = Mathf.Max(1f, maxHealth);
            Current = Max;
            Changed?.Invoke(this);
        }

        public void TakeDamage(float damage, Team sourceTeam)
        {
            if (IsDead || sourceTeam == Team)
            {
                return;
            }

            var appliedDamage = Mathf.Max(0f, damage);
            Current = Mathf.Max(0f, Current - appliedDamage);
            Changed?.Invoke(this);
            Damaged?.Invoke(this, appliedDamage);

            if (IsDead)
            {
                Died?.Invoke(this);
            }
        }
    }
}
