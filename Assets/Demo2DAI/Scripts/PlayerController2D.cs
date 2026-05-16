using System;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        private const float MaxMoveSpeed = 7.5f;
        private const float GroundAcceleration = 70f;
        private const float GroundDeceleration = 80f;
        private const float AirAcceleration = 45f;
        private const float JumpVelocity = 14f;
        private const float CoyoteTime = 0.12f;
        private const float JumpBufferTime = 0.12f;
        private const float JumpCutMultiplier = 0.45f;
        private const float FallGravityMultiplier = 1.8f;
        private const float GroundCheckDistance = 0.08f;
        private const float MagnetDuration = 6f;
        private const float DefaultMagnetRadius = 5f;

        private Rigidbody2D body;
        private BoxCollider2D boxCollider;
        private SpriteRenderer spriteRenderer;
        private Sprite[] idleFrames;
        private Sprite[] runFrames;
        private Sprite jumpFrame;
        private Sprite fallFrame;
        private LayerMask groundMask;
        private bool inputEnabled = true;
        private float moveInput;
        private float animationTimer;
        private int animationFrame;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private float magnetTimer;

        public bool IsMagnetActive => magnetTimer > 0f;
        public float MagnetRadius => DefaultMagnetRadius;

        public void Initialize(Sprite[] idle, Sprite[] run, Sprite jump, Sprite fall, LayerMask platformMask)
        {
            body = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            idleFrames = idle;
            runFrames = run;
            jumpFrame = jump;
            fallFrame = fall;
            groundMask = platformMask;

            body.freezeRotation = true;
            body.gravityScale = 1f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            spriteRenderer.sprite = idleFrames[0];
        }

        public void StopInput()
        {
            inputEnabled = false;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        public void Bounce(float velocity)
        {
            var currentVelocity = body.linearVelocity;
            currentVelocity.y = velocity;
            body.linearVelocity = currentVelocity;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
        }

        public void ActivateMagnet()
        {
            magnetTimer = MagnetDuration;
        }

        private void Update()
        {
            if (!inputEnabled)
            {
                return;
            }

            moveInput = GetHorizontalInput();
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                jumpBufferTimer = JumpBufferTime;
            }

            if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow))
            {
                var velocity = body.linearVelocity;
                if (velocity.y > 0f)
                {
                    velocity.y *= JumpCutMultiplier;
                    body.linearVelocity = velocity;
                }
            }

            if (jumpBufferTimer > 0f)
            {
                jumpBufferTimer -= Time.deltaTime;
            }

            if (magnetTimer > 0f)
            {
                magnetTimer -= Time.deltaTime;
            }

            UpdateAnimation();
        }

        private void FixedUpdate()
        {
            if (!inputEnabled)
            {
                return;
            }

            var grounded = IsGrounded();
            coyoteTimer = grounded ? CoyoteTime : coyoteTimer - Time.fixedDeltaTime;

            var velocity = body.linearVelocity;
            var targetSpeed = moveInput * MaxMoveSpeed;
            var acceleration = grounded
                ? (Math.Abs(moveInput) > 0.05f ? GroundAcceleration : GroundDeceleration)
                : AirAcceleration;
            velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);

            if (jumpBufferTimer > 0f && coyoteTimer > 0f)
            {
                velocity.y = JumpVelocity;
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
            }
            else if (velocity.y < 0f)
            {
                velocity.y += Physics2D.gravity.y * (FallGravityMultiplier - 1f) * Time.fixedDeltaTime;
            }

            if (Camera.main != null)
            {
                var leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero).x + 0.5f;
                var pos = body.position;
                if (pos.x < leftEdge)
                {
                    pos.x = leftEdge;
                    if (velocity.x < 0f)
                    {
                        velocity.x = 0f;
                    }
                    body.position = pos;
                }
            }

            body.linearVelocity = velocity;
        }

        private float GetHorizontalInput()
        {
            var value = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                value -= 1f;
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                value += 1f;
            }

            return Mathf.Clamp(value, -1f, 1f);
        }

        private bool IsGrounded()
        {
            var bounds = boxCollider.bounds;
            var origin = new Vector2(bounds.center.x, bounds.min.y - GroundCheckDistance * 0.5f);
            var size = new Vector2(bounds.size.x * 0.86f, GroundCheckDistance);
            return Physics2D.OverlapBox(origin, size, 0f, groundMask) != null;
        }

        private void UpdateAnimation()
        {
            if (body.linearVelocity.y > 0.2f && jumpFrame != null)
            {
                spriteRenderer.sprite = jumpFrame;
                return;
            }

            if (body.linearVelocity.y < -0.35f && fallFrame != null)
            {
                spriteRenderer.sprite = fallFrame;
                return;
            }

            var moving = Math.Abs(moveInput) > 0.05f;
            var frames = moving ? runFrames : idleFrames;
            animationTimer += Time.deltaTime;
            var frameDuration = moving ? 0.1f : 0.35f;
            if (animationTimer >= frameDuration)
            {
                animationTimer = 0f;
                animationFrame = (animationFrame + 1) % frames.Length;
                spriteRenderer.sprite = frames[animationFrame];
            }

            if (Math.Abs(moveInput) > 0.05f)
            {
                spriteRenderer.flipX = moveInput < 0f;
            }
        }
    }
}
