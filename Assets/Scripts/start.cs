using UnityEngine;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour
{
    public void OpenLevelMenu()
    {
        SceneManager.LoadScene("LevelMenu");
    }
}