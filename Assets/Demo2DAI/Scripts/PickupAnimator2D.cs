using UnityEngine;

namespace TestDemo.Demo2DAI
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PickupAnimator2D : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Sprite[] frames;
        private Vector3 currentBobOffset;
        private float frameTimer;
        private int frameIndex;
        private bool rotate;
        private bool floatMotion;

        public void Initialize(Sprite[] animationFrames, bool rotateAroundZ, bool bob)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            frames = animationFrames;
            rotate = rotateAroundZ;
            floatMotion = bob;

            if (frames != null && frames.Length > 0)
            {
                spriteRenderer.sprite = frames[0];
            }
        }

        private void Update()
        {
            if (frames != null && frames.Length > 1)
            {
                frameTimer += Time.deltaTime;
                if (frameTimer >= 0.09f)
                {
                    frameTimer = 0f;
                    frameIndex = (frameIndex + 1) % frames.Length;
                    spriteRenderer.sprite = frames[frameIndex];
                }
            }

            if (rotate)
            {
                transform.Rotate(0f, 0f, 140f * Time.deltaTime);
            }

            if (floatMotion)
            {
                var nextOffset = Vector3.up * (Mathf.Sin(Time.time * 3.2f) * 0.12f);
                transform.position += nextOffset - currentBobOffset;
                currentBobOffset = nextOffset;
            }
        }
    }
}
