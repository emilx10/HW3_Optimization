using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AppSceneLoader : MonoBehaviour
{
    private const int TargetFrameRate = 60;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFrameRate;
    }

    private IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);

        yield return SceneManager.LoadSceneAsync("UI", LoadSceneMode.Additive);

        AsyncOperation menuLoad = SceneManager.LoadSceneAsync("Main Menu", LoadSceneMode.Additive);
        yield return menuLoad;

        Scene mainMenu = SceneManager.GetSceneByName("Main Menu");
        SceneManager.SetActiveScene(mainMenu);
    }
}
