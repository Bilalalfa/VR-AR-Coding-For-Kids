using UnityEngine;

public class CloseInfografis : MonoBehaviour
{
    public GameObject mainMenu; // tambahin ini

    public void ClosePanel()
    {
        gameObject.SetActive(false); // tutup infografis

        if (mainMenu != null)
        {
            mainMenu.SetActive(true); // munculin menu lagi
        }
    }
}