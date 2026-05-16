using UnityEngine;

namespace TestDemo.Demo3DAI
{
    public sealed class FaceCamera : MonoBehaviour
    {
        private void LateUpdate()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position, Vector3.up);
        }
    }
}
