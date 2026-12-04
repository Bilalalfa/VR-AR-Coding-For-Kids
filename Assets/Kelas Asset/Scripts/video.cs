using UnityEngine;

public class VideoController : MonoBehaviour
{
    public GameObject videoPanel;

    public void CloseVideo()
    {
        videoPanel.SetActive(false);
    }
}