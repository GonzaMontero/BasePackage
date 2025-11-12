using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Template.BaseClasses;

namespace Template.Utils
{
    public class AsyncLoaderManager : MonoBehaviourSingleton<AsyncLoaderManager>
    {
        public float CurrentLoadProgress;

        public void InitiateSceneLoad(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        IEnumerator LoadSceneAsync(string sceneName)
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName);

            while (!loadOperation.isDone)
            {
                CurrentLoadProgress = Mathf.Clamp01(loadOperation.progress / 0.9f);
                yield return null;
            }
        }
    }
}