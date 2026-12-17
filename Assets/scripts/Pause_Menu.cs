using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject container; 
   

   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            container.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    public void Resume_button()
    {
        container.SetActive(false);
         
            Time.timeScale = 1f;
        
    }
    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
}
