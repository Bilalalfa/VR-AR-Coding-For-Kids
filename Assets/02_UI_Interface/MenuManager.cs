using UnityEngine;
using UnityEngine.Video;

public class ContentManager : MonoBehaviour
{
    [Header("Content Objects")]
    public GameObject infographic;
    public GameObject videoObject;
    public GameObject powerpoint;
    public GameObject chatgptCanvas;

    [Header("Optional Video Player")]
    public VideoPlayer videoPlayer;

    private void Start()
    {
        CloseAll();
    }

    public void OpenInfographic()
    {
        CloseAll();
        if (infographic != null)
            infographic.SetActive(true);
    }

    public void OpenVideo()
    {
        CloseAll();
        if (videoObject != null)
            videoObject.SetActive(true);

        if (videoPlayer != null)
            videoPlayer.Play();
    }

    public void OpenPowerPoint()
    {
        CloseAll();
        if (powerpoint != null)
            powerpoint.SetActive(true);
    }

    public void OpenChatGPT()
    {
        CloseAll();
        if (chatgptCanvas != null)
            chatgptCanvas.SetActive(true);
    }

    public void CloseAll()
    {
        if (infographic != null)
            infographic.SetActive(true);

        if (videoObject != null)
            videoObject.SetActive(false);

        if (powerpoint != null)
            powerpoint.SetActive(false);

        if (chatgptCanvas != null)
            chatgptCanvas.SetActive(true);

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }

    public void GoToFirstMenu()
    {
        CloseAll();
        UnityEngine.SceneManagement.SceneManager.LoadScene("FirstMenu");
    }
}