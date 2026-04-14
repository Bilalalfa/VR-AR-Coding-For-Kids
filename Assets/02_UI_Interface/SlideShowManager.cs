using UnityEngine;
using UnityEngine.UI;

public class SlideShowManager : MonoBehaviour
{
    [Header("Pengaturan Slide")]
    public Image layarPPT;       // Layar tempat gambar ditampilkan
    public Sprite[] daftarSlide; // Kumpulan gambar slide PPT

    private int slideSaatIni = 0;

    void Start()
    {
        // Tampilkan slide pertama saat mulai
        if (daftarSlide.Length > 0)
        {
            TampilkanSlide(0);
        }
    }

    public void NextSlide()
    {
        if (slideSaatIni < daftarSlide.Length - 1)
        {
            slideSaatIni++;
            TampilkanSlide(slideSaatIni);
        }
    }

    public void PrevSlide()
    {
        if (slideSaatIni > 0)
        {
            slideSaatIni--;
            TampilkanSlide(slideSaatIni);
        }
    }

    private void TampilkanSlide(int index)
    {
        layarPPT.sprite = daftarSlide[index];
    }
}