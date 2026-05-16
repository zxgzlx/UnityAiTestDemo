using UnityEngine;

namespace TestDemo.Demo3DAI
{
    public sealed class Demo3DAIBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            gameObject.AddComponent<Demo3DAIGameBootstrap>();
        }
    }
}
