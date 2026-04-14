using UnityEngine;
using UnityEngine.Video;

public class ContentSwitcher : MonoBehaviour
{
    [Header("Daftar Konten")]
    public GameObject videoObject;
    public GameObject pptObject;
    public GameObject infoObject;

    [Header("Komponen Video")]
    public VideoPlayer videoPlayer;

    // Fungsi untuk menampilkan Video
    public void TampilkanVideo()
    {
        videoObject.SetActive(true);
        pptObject.SetActive(false);
        infoObject.SetActive(false);

        // Mulai putar video secara otomatis saat tab dipilih
        videoPlayer.Play();
    }

    // Fungsi untuk menampilkan PPT
    public void TampilkanPPT()
    {
        videoObject.SetActive(false);
        pptObject.SetActive(true);
        infoObject.SetActive(false);

        // Matikan suara video agar tidak bocor saat baca PPT
        videoPlayer.Pause();
    }

    // Fungsi untuk menampilkan Infografis
    public void TampilkanInfografis()
    {
        videoObject.SetActive(false);
        pptObject.SetActive(false);
        infoObject.SetActive(true);

        videoPlayer.Pause();
    }
}