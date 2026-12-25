using UnityEngine;
using UnityEngine.SceneManagement;

public class Quit : MonoBehaviour
{
    public void QuitARScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
