using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadNewClass()
    {
        SceneManager.LoadScene("Class2");
    }

    public void LoadClass1()
    {
        SceneManager.LoadScene("Class3");
    }

    public void LoadClass2()
    {
        SceneManager.LoadScene("Class4");
    }

    public void LoadClass3()
    {
        SceneManager.LoadScene("Class5");
    }

    public void LoadClass4()
    {
        SceneManager.LoadScene("Class6");
    }

    public void LoadGameLV1()
    {
        Debug.Log("Masuk ke Game_LV1");
        SceneManager.LoadScene("Game_LV1");
    }

    public void LoadGameLV2()
    {
        Debug.Log("Masuk ke Game_LV2");
        SceneManager.LoadScene("Game_LV2");
    }

    public void LoadGameLV3()
    {
        Debug.Log("Masuk ke Game_LV3");
        SceneManager.LoadScene("Game_LV3");
    }

    public void LoadGameLV4()
    {
        Debug.Log("Masuk ke Game_LV4");
        SceneManager.LoadScene("Game_LV4");
    }

    public void LoadGameLV5()
    {
        Debug.Log("Masuk ke Game_LV5");
        SceneManager.LoadScene("Game_LV5");
    }

    public void LoadFirstMenu()
    {
        SceneManager.LoadScene("FirstMenu");
    }
}