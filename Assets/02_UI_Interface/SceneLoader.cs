using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadNewClass()
    {
        SceneManager.LoadScene("class");
    }

    public void LoadGameLV1()
    {
        Debug.Log("Masuk ke Game_LV1");
        SceneManager.LoadScene("Game_LV1");
    }

    public void LoadFirstMenu()
    {
        SceneManager.LoadScene("FirstMenu");
    }
}