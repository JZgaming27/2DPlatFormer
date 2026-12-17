using UnityEngine;
using UnityEngine.UI;
public class NewLevelButton : MonoBehaviour
{
    public int level;
    private void Start()
    {
     Button button = GetComponent<Button>();
        if (PlayerPrefs.GetInt("levelreached") < level)
        {
            Debug.Log("hoi");
            button.interactable = false;
        }
    }


}
