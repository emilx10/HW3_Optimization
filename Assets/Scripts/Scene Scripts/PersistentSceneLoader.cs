using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PersistentSceneLoader
{
    private const string UISceneName = "UI";
    private const string MainMenuSceneName = "Main Menu";
    private const string BootstrapSceneName = "Bootstrap";

    private static readonly string[] GameplaySceneNames =
    {
        "Level 1",
        "Level 2 Light",
        "Level 2 Heavy",
    };

    public static void LoadGameplayScene(string sceneName)
    {
        Runner.Instance.StartCoroutine(LoadGameplaySceneRoutine(sceneName));
    }

    public static void StartGame()
    {
        Runner.Instance.StartCoroutine(StartGameRoutine());
    }

    private static IEnumerator StartGameRoutine()
    {
        yield return EnsureUISceneLoaded();
        yield return UnloadIfLoaded(MainMenuSceneName);
        yield return UnloadIfLoaded(BootstrapSceneName);
        yield return LoadGameplaySceneRoutine("Level 1");
    }

    private static IEnumerator LoadGameplaySceneRoutine(string sceneName)
    {
        yield return EnsureUISceneLoaded();

        foreach (string gameplaySceneName in GameplaySceneNames)
        {
            yield return UnloadIfLoaded(gameplaySceneName);
        }

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        while (loadOperation != null && !loadOperation.isDone)
        {
            yield return null;
        }

        Scene loadedScene = SceneManager.GetSceneByName(sceneName);
        if (loadedScene.IsValid() && loadedScene.isLoaded)
        {
            SceneManager.SetActiveScene(loadedScene);
        }
    }

    private static IEnumerator EnsureUISceneLoaded()
    {
        Scene uiScene = SceneManager.GetSceneByName(UISceneName);
        if (uiScene.IsValid() && uiScene.isLoaded)
        {
            yield break;
        }

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(UISceneName, LoadSceneMode.Additive);
        while (loadOperation != null && !loadOperation.isDone)
        {
            yield return null;
        }
    }

    private static IEnumerator UnloadIfLoaded(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            yield break;
        }

        AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(scene);
        while (unloadOperation != null && !unloadOperation.isDone)
        {
            yield return null;
        }
    }

    private sealed class Runner : MonoBehaviour
    {
        private static Runner instance;

        public static Runner Instance
        {
            get
            {
                if (instance != null)
                {
                    return instance;
                }

                GameObject runnerObject = new GameObject(nameof(PersistentSceneLoader));
                Object.DontDestroyOnLoad(runnerObject);
                instance = runnerObject.AddComponent<Runner>();
                return instance;
            }
        }
    }
}
