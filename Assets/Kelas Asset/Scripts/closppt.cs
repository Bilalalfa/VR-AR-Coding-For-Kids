using UnityEngine;

public class ClosePPT : MonoBehaviour
{
    public GameObject mainMenu;

    public void ClosePanel()
    {
        gameObject.SetActive(false); // tutup panel PPT

        if (mainMenu != null)
        {
            mainMenu.SetActive(true); // munculin menu lagi
        }
    }
}