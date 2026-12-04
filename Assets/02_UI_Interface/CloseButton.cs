using UnityEngine;

public class ClosePanel : MonoBehaviour
{
    public GameObject panelToClose;

    public void CloseThisPanel()
    {
        if (panelToClose != null)
        {
            panelToClose.SetActive(false);
        }
    }
}