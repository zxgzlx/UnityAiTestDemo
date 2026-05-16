using TestDemo.Common;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Demo2DAIBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            DemoSceneUi.Build("Demo2DAI", new Color(0.17f, 0.12f, 0.2f, 1f));
        }
    }
}
