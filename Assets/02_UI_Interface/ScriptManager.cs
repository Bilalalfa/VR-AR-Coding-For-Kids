using UnityEngine;

public class ScriptManager : MonoBehaviour
{
    // Masukkan Canvas Infografis ke sini di Inspector
    public GameObject infographicCanvas;

    // Fungsi ini yang akan dipanggil saat tombol diklik
    public void ToggleInfografis()
    {
        if (infographicCanvas != null)
        {
            // Ini akan membalikkan kondisi (kalau aktif jadi mati, kalau mati jadi aktif)
            bool isActive = infographicCanvas.activeSelf;
            infographicCanvas.SetActive(!isActive);
        }
    }
}