using UnityEngine.SceneManagement;

namespace TestDemo.Common
{
    public static class SceneLoader
    {
        public static void LoadMainScene()
        {
            LoadScene(SceneNames.MainScene);
        }

        public static void LoadDemo3DAI()
        {
            LoadScene(SceneNames.Demo3DAI);
        }

        public static void LoadDemo2DAI()
        {
            LoadScene(SceneNames.Demo2DAI);
        }

        public static void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
