using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CommandManager : MonoBehaviour
{
    [Header("Referensi Sistem")]
    [Tooltip("Tarik objek Kucing ke kotak ini")]
    public CharController charController;

    [Header("Daftar Sockets (Urutkan dari Kiri ke Kanan)")]
    public List<XRSocketInteractor> programSockets;

    // --- FUNGSI UTAMA (TOMBOL PLAY) ---
    public void CompileAndExecute()
    {
        List<CommandType> compiledProgram = new List<CommandType>();
        Debug.Log("MENGANALISA PAPAN PROGRAM...");

        for (int i = 0; i < programSockets.Count; i++)
        {
            XRSocketInteractor socket = programSockets[i];

            if (socket == null) continue; // Pengaman slot kosong

            if (socket.hasSelection)
            {
                // Ambil objek 3D yang nempel di soket
                GameObject attachedObject = socket.interactablesSelected[0].transform.gameObject;
                CommandBlock block = attachedObject.GetComponent<CommandBlock>();

                if (block != null)
                {
                    // 🔴 LOGIKA BARU: Cek apakah ini balok Loop (Membaca ke Kiri)
                    if (block.commandType == CommandType.LoopCustom)
                    {
                        // Pastikan ada balok di sebelah kirinya
                        if (compiledProgram.Count > 0)
                        {
                            // Intip balok terakhir yang baru masuk ke daftar (balok sebelah kiri)
                            CommandType perintahKiri = compiledProgram[compiledProgram.Count - 1];

                            // Ambil angka loop dari balok UI (Minimal 1)
                            int angkaLoop = Mathf.Max(1, block.loopCount);

                            // Kurangi 1, karena balok aslinya sudah masuk daftar dan akan jalan 1x
                            int jumlahTambahan = angkaLoop - 1;

                            // Fotokopi perintahnya!
                            for (int j = 0; j < jumlahTambahan; j++)
                            {
                                compiledProgram.Add(perintahKiri);
                            }

                            Debug.Log($"[LOOP] Blok [{perintahKiri}] digandakan tambahan {jumlahTambahan} kali.");
                        }
                        else
                        {
                            Debug.LogWarning("⚠️ Balok Loop ditaruh di awal! Tidak ada blok di kirinya untuk digandakan.");
                        }
                    }
                    // 🟢 JIKA INI BALOK NORMAL (Maju, Putar, dll)
                    else
                    {
                        compiledProgram.Add(block.commandType);
                        Debug.Log($"[SUKSES] Membaca blok {block.commandType}");
                    }
                }
            }
        }

        // TAHAP EKSEKUSI
        if (compiledProgram.Count > 0)
        {
            if (charController != null)
            {
                // Eksekusi jalan!
                charController.StartExecution(compiledProgram);
            }
        }
        else
        {
            Debug.LogError("Papan kosong atau hanya berisi balok Loop di awal!");
        }
    }

    // --- FUNGSI RESET (TOMBOL RESET) ---
    public void ResetProgram()
    {
        Debug.Log("MENGHAPUS SEMUA BLOK DARI PAPAN...");

        // 1. Bersihkan Balok di Papan dengan Aman (Bebas Error C++)
        foreach (XRSocketInteractor socket in programSockets)
        {
            if (socket == null) continue;

            if (socket.hasSelection)
            {
                // Ambil data balok yang sedang menempel (Gunakan tipe interface XR yang benar)
                IXRSelectInteractable attachedInteractable = socket.interactablesSelected[0];
                GameObject attachedObject = attachedInteractable.transform.gameObject;

                // TAHAP KRUSIAL: Paksa Socket melepaskan baloknya secara resmi sebelum dihancurkan!
                if (socket.interactionManager != null)
                {
                    socket.interactionManager.SelectCancel((IXRSelectInteractor)socket, attachedInteractable);
                }

                // Setelah terlepas dengan aman, baru boleh dihancurkan
                Destroy(attachedObject);
            }
        }

        // 2. Pulangkan Kucing ke Garis Start
        if (charController != null)
        {
            charController.ResetKarakter();
        }

        Debug.Log("[RESET] Papan bersih tanpa Error, dan Kucing kembali ke Start!");
    }

    public void GoToFirstMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("FirstMenu");
    }
}