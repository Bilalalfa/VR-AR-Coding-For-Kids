using UnityEngine;

public class Closevideo : MonoBehaviour
{
    public GameObject videoPanel; // 👈 tambahin ini
    public GameObject mainMenuu;

    public void ClosePanel()
    {
        if (videoPanel != null)
        {
            videoPanel.SetActive(false); // ini yang nutup panel beneran
        }
        else
        {
            Debug.LogError("videoPanel belum di-assign!");
        }

        if (mainMenuu != null)
        {
            mainMenuu.SetActive(true);
        }
    }
}