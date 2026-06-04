using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMusic : MonoBehaviour
{
    private static MenuMusic instance;

    private void Awake()
    {
        // Biar musik ga duplicate
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        // Musik hanya di Menu & LevelMenu
        if (sceneName != "_Menu" && sceneName != "LevelMenu")
        {
            Destroy(gameObject);
        }
    }
}