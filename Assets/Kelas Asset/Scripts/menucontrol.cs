using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject infografisPanel;
    public GameObject videoPanel;
    public GameObject pptPanel;

    public void OpenInfografis()
    {
        CloseAll();
        mainMenuPanel.SetActive(true);
        infografisPanel.SetActive(true);
    }

    public void OpenVideo()
    {
        CloseAll();
        mainMenuPanel.SetActive(true);
        videoPanel.SetActive(true);
    }

    public void OpenPPT()
    {
        CloseAll();
        mainMenuPanel.SetActive(true);
        pptPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        CloseAll();
        mainMenuPanel.SetActive(true);
    }

    void CloseAll()
    {
        infografisPanel.SetActive(true);
        videoPanel.SetActive(false);
        pptPanel.SetActive(false);
    }
}