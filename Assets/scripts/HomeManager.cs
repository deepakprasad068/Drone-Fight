using UnityEngine;

public class HomeManager : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }

    public void sceanMovement(int sceneIndex)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneIndex);
    }

}




