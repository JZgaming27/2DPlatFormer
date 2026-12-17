using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public string nextLevelName;
    public int nextlevelvalue;
    public void LoadCurrentScene()
    {
        PlayerPrefs.SetInt("levelreached", nextlevelvalue);
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
        Time.timeScale = 1.0f;
    }
}
