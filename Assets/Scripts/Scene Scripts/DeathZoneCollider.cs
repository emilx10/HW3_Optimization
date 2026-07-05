using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZoneCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (SceneManager.GetActiveScene().name == "Level 1")
        {
            if (other.CompareTag("MainCamera"))
            {
                PersistentSceneLoader.LoadGameplayScene("Level 1");
            }
        }
        else if(SceneManager.GetActiveScene().name == "Level 2 Heavy")
        {
            if (other.CompareTag("MainCamera"))
            {
                PersistentSceneLoader.LoadGameplayScene("Level 2 Heavy");
            }
        }
        else
        {
            if (other.CompareTag("MainCamera"))
            {
                PersistentSceneLoader.LoadGameplayScene("Level 2 Light");
            }
        }
    }
}
