using UnityEngine;
using UnityEngine.Video;

public class CloseVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject screen;
    public RenderTexture renderTexture;

    public void Close()
    {
        // stop video
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        // clear render texture (INI KUNCI)
        if (renderTexture != null)
        {
            renderTexture.Release();
            RenderTexture.active = renderTexture;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = null;
        }

        // matikan layar
        if (screen != null)
        {
            screen.SetActive(false);
        }
    }
}