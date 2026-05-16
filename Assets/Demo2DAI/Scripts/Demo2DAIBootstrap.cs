using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Demo2DAIBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            gameObject.AddComponent<Demo2DAIGameBootstrap>();
        }
    }
}
