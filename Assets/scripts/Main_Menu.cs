using UnityEngine;
using UnityEngine.SceneManagement;

public class Main_Menu : MonoBehaviour
{
    public GameObject startMainMenu;
    public GameObject levelSelectl;
    public void StartGame(string sceneName)

    {
        SceneManager.LoadScene(sceneName);
        
    }
    public void GoToLevelSelect()
    {
        startMainMenu.SetActive(false);
        levelSelectl.SetActive(true);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
