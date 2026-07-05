using UnityEngine;

public class SceneChange : MonoBehaviour
{
    public void StartGame()
    {
        PersistentSceneLoader.StartGame();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
