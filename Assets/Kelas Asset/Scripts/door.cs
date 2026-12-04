using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    public void GoToNextScene()
    {
        SceneManager.LoadScene("NamaSceneTujuan");
    }
}