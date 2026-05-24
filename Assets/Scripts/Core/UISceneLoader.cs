using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightNShadowSurvivor
{
    public class UISceneLoader : MonoBehaviour
    {
        [SerializeField] private string uiSceneName = "UIScene";

        private void Awake()
        {
            // Check if already loaded
            bool isLoaded = false;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).name == uiSceneName)
                {
                    isLoaded = true;
                    break;
                }
            }

            if (!isLoaded)
            {
                SceneManager.LoadScene(uiSceneName, LoadSceneMode.Additive);
            }
        }
    }
}
