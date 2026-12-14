using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour
{
    public void LoadGame()
    {
      SceneManager.LoadScene("BOCA");  
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
