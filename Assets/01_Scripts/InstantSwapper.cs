using System.Collections; // Wajib ditambahkan untuk Coroutine
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InstantSwapper : MonoBehaviour
{
    // Memori global untuk mengingat balok pertama yang diklik pemain
    public static InstantSwapper balokPertama;

    [Header("Informasi Balok")]
    public XRSocketInteractor socketSaatIni;
    private XRGrabInteractable grabInteractable;

    // Untuk efek menyala (Visual Feedback)
    private Renderer meshRenderer;
    private Color warnaAsli;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        meshRenderer = GetComponentInChildren<Renderer>();
        if (meshRenderer != null) warnaAsli = meshRenderer.material.color;
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnBalokDiklik);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnBalokDiklik);
    }

    private void OnBalokDiklik(SelectEnterEventArgs args)
    {
        IXRSelectInteractor interactor = args.interactorObject;

        // JIKA YANG MENGKLIK ADALAH SOKET (Saat game baru mulai)
        if (interactor is XRSocketInteractor socket)
        {
            socketSaatIni = socket;
            return;
        }

        // --- JIKA YANG MENGKLIK ADALAH TANGAN / LASER PEMAIN ---
        // Jangan eksekusi sekarang! Kita pindahkan ke Coroutine agar Unity punya waktu bernapas.
        StartCoroutine(ProsesKlikAman(interactor));
    }

    // 🔴 INI KUNCI ANTI-ERROR NYA
    private IEnumerator ProsesKlikAman(IXRSelectInteractor tangan)
    {
        // ⏳ TUNGGU 1 FRAME agar sistem XR Unity selesai mendaftarkan genggaman
        yield return null;

        // 1. Tolak Genggaman dengan aman (setelah sistem stabil)
        if (grabInteractable.interactionManager != null)
        {
            grabInteractable.interactionManager.SelectCancel(tangan, grabInteractable);

            // 2. Kembalikan balok ke soketnya dengan cepat
            if (socketSaatIni != null)
            {
                socketSaatIni.interactionManager.SelectEnter((IXRSelectInteractor)socketSaatIni, grabInteractable);
            }
        }

        // 3. --- LOGIKA PUZZLE (TUKAR POSISI) ---
        if (balokPertama == null)
        {
            balokPertama = this;
            UbahWarna(Color.yellow); // Nyalakan warna kuning
            Debug.Log("🟡 Balok 1 Dipilih!");
        }
        else if (balokPertama == this)
        {
            balokPertama = null;
            UbahWarna(warnaAsli); // Matikan lampu kuning
            Debug.Log("⚪ Batal Memilih.");
        }
        else
        {
            InstantSwapper balokKedua = this;

            if (balokPertama.socketSaatIni != null && balokKedua.socketSaatIni != null)
            {
                LakukanSwap(balokPertama, balokKedua);
            }

            // Bersihkan memori dan kembalikan warna seperti semula
            balokPertama.UbahWarna(balokPertama.warnaAsli);
            balokKedua.UbahWarna(balokKedua.warnaAsli);
            balokPertama = null;
        }
    }

    private void LakukanSwap(InstantSwapper b1, InstantSwapper b2)
    {
        XRSocketInteractor s1 = b1.socketSaatIni;
        XRSocketInteractor s2 = b2.socketSaatIni;

        // 1. Cabut kedua balok dari soketnya 
        s1.interactionManager.SelectCancel((IXRSelectInteractor)s1, b1.grabInteractable);
        s2.interactionManager.SelectCancel((IXRSelectInteractor)s2, b2.grabInteractable);

        // 2. Masukkan ke soket tetangganya secara bersilang
        s1.interactionManager.SelectEnter((IXRSelectInteractor)s1, b2.grabInteractable);
        s2.interactionManager.SelectEnter((IXRSelectInteractor)s2, b1.grabInteractable);

        // 3. Update data rumah soket mereka
        b1.socketSaatIni = s2;
        b2.socketSaatIni = s1;

        Debug.Log("🔄 SWAP INSTAN BERHASIL!");
    }

    private void UbahWarna(Color warna)
    {
        if (meshRenderer != null) meshRenderer.material.color = warna;
    }
}