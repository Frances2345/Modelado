using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void LoadMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void LoadTrabajoModelado()
    {
        SceneManager.LoadScene("TrabajoModelado");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
