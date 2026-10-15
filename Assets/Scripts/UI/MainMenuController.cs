using UnityEngine;
using UnityEngine.SceneManagement;

// Класс реализует взаимодействие с кнопками в главном меню

public class MainMenuController : MonoBehaviour
{
    public void OpenARScene()
    {
        SceneManager.LoadScene("ARViewer");
    }
    public void OpenSettings()
    {
        
    }
    public void QuitApp()
    {
        Application.Quit();
    }
}
