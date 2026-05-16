using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class RunnerCamera2D : MonoBehaviour
    {
        private Transform target;
        private float highestX;
        private Vector3 velocity;

        public void Initialize(Transform followTarget)
        {
            target = followTarget;
            highestX = target.position.x;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            highestX = Mathf.Max(highestX, target.position.x);
            var desired = new Vector3(highestX + 4f, Mathf.Clamp(target.position.y + 1.5f, 0.5f, 6f), -10f);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, 0.16f);
        }
    }
}
