using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OpenLevelsMenu()
    {
        SceneManager.LoadScene("LevelMenu");
    }
}