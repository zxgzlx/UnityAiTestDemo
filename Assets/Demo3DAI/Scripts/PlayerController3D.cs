using UnityEngine;

namespace TestDemo.Demo3DAI
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController3D : MonoBehaviour
    {
        private const float MoveSpeed = 6f;
        private const float Gravity = -20f;
        private const float MouseSensitivity = 2.2f;
        private const float CameraDistance = 6f;
        private const float CameraHeight = 2f;

        private CharacterController controller;
        private Shooter shooter;
        private Transform cameraTransform;
        private float yaw;
        private float pitch = 18f;
        private float verticalVelocity;

        public void Initialize(Shooter playerShooter)
        {
            shooter = playerShooter;
        }

        public void SetCamera(Transform targetCamera)
        {
            cameraTransform = targetCamera;
            yaw = transform.eulerAngles.y;
            UpdateCameraPosition();
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            UpdateLook();
            UpdateMovement();
            UpdateAim();

            if (Input.GetMouseButton(0) && shooter != null)
            {
                shooter.TryShootAt(GetAimPoint());
            }
        }

        private void LateUpdate()
        {
            UpdateCameraPosition();
        }

        private void UpdateLook()
        {
            yaw += Input.GetAxis("Mouse X") * MouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * MouseSensitivity;
            pitch = Mathf.Clamp(pitch, -20f, 60f);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void UpdateMovement()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);

            var yawRotation = Quaternion.Euler(0f, yaw, 0f);
            var move = yawRotation * new Vector3(input.x, 0f, input.y);

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += Gravity * Time.deltaTime;
            move.y = verticalVelocity;

            controller.Move(move * MoveSpeed * Time.deltaTime);
        }

        private void UpdateCameraPosition()
        {
            if (cameraTransform == null)
            {
                return;
            }

            var target = transform.position + Vector3.up * CameraHeight;
            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            cameraTransform.position = target - rotation * Vector3.forward * CameraDistance;
            cameraTransform.rotation = Quaternion.LookRotation(target - cameraTransform.position, Vector3.up);
        }

        private void UpdateAim()
        {
            if (shooter == null || cameraTransform == null)
            {
                return;
            }

            shooter.AimAt(GetAimPoint());
        }

        private Vector3 GetAimPoint()
        {
            if (cameraTransform == null)
            {
                return transform.position + transform.forward * 30f;
            }

            var ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore))
            {
                var ownHealth = hit.collider.GetComponentInParent<Health>();
                if (ownHealth == null || ownHealth.Team != Team.Player)
                {
                    return hit.point;
                }
            }

            return ray.origin + ray.direction * 80f;
        }
    }
}
