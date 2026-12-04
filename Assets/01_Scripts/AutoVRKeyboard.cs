using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AutoVRKeyboard : MonoBehaviour
{
    [Header("Referensi UI")]
    public TextMeshProUGUI layarTeks;
    public GameObject prefabTombol;
    public Transform wadahTombol;

    [Header("Referensi Sistem")]
    [Tooltip("Masukkan objek Canvas Utama Keyboard ke sini")]
    public GameObject canvasKeyboardUtama;

    private string[] susunanKeyboard = new string[]
    {
        "1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
        "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P",
        "A", "S", "D", "F", "G", "H", "J", "K", "L", "DEL",
        "Z", "X", "C", "V", "B", "N", "M", "SPACE", "ENTER"
    };

    void Start()
    {
        RakitKeyboardOtomatis();

        // Sembunyikan keyboard secara otomatis setelah tombol selesai dirakit
        TutupKeyboard();
    }

    void RakitKeyboardOtomatis()
    {
        foreach (string tombol in susunanKeyboard)
        {
            GameObject tombolBaru = Instantiate(prefabTombol, wadahTombol);
            tombolBaru.name = "Tombol_" + tombol;

            TextMeshProUGUI teksTombol = tombolBaru.GetComponentInChildren<TextMeshProUGUI>();
            if (teksTombol != null) teksTombol.text = tombol;

            Button komponenButton = tombolBaru.GetComponent<Button>();

            if (tombol == "SPACE") komponenButton.onClick.AddListener(() => Spasi());
            else if (tombol == "DEL") komponenButton.onClick.AddListener(() => HapusHuruf());
            else if (tombol == "ENTER") komponenButton.onClick.AddListener(() => SelesaiEnter());
            else komponenButton.onClick.AddListener(() => KetikHuruf(tombol));
        }
    }

    public void KetikHuruf(string huruf)
    {
        layarTeks.text += huruf;
    }

    public void HapusHuruf()
    {
        if (layarTeks.text.Length > 0)
        {
            layarTeks.text = layarTeks.text.Substring(0, layarTeks.text.Length - 1);
        }
    }

    public void Spasi()
    {
        layarTeks.text += " ";
    }

    // --- FUNGSI BARU UNTUK MENGONTROL VISIBILITAS ---

    public void MunculkanKeyboard()
    {
        canvasKeyboardUtama.SetActive(true);
    }

    public void TutupKeyboard()
    {
        canvasKeyboardUtama.SetActive(false);
    }

    public void SelesaiEnter()
    {
        Debug.Log("Input Selesai: " + layarTeks.text);
        layarTeks.text += "\n";

        // Otomatis menutup keyboard saat pemain menekan ENTER
        TutupKeyboard();
    }
}