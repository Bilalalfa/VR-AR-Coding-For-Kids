using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickGameLV1Button : MonoBehaviour
{
    public void GoToGameLV1()
    {
        Debug.Log("QUICK GAME LV1 KEPANGGIL");
        SceneManager.LoadScene("Game_LV1");
    }
}