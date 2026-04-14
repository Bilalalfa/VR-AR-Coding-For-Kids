using UnityEngine;

public class GerakKamera : MonoBehaviour
{
    public float kecepatanJalan = 5.0f;
    public float kecepatanNengok = 2.0f;

    private float rotasiX = 0.0f;
    private float rotasiY = 0.0f;

    void Start()
    {
        // Mengunci dan menyembunyikan kursor mouse di tengah layar saat Play
        Cursor.lockState = CursorLockMode.Locked;

        // TAMBAHAN BARU: Membaca rotasi awal kamera dari Inspector
        // Agar saat di-Play, kamera tidak mereset pandangannya ke arah lain
        Vector3 rotasiAwal = transform.eulerAngles;
        rotasiX = rotasiAwal.x;
        rotasiY = rotasiAwal.y;
    }

    void Update()
    {
        // 1. Mengatur pandangan (Nengok pakai Mouse)
        rotasiY += kecepatanNengok * Input.GetAxis("Mouse X");
        rotasiX -= kecepatanNengok * Input.GetAxis("Mouse Y");
        rotasiX = Mathf.Clamp(rotasiX, -90f, 90f); // Mencegah kamera muter 360 derajat ke belakang

        // Pastikan sumbu Z diset 0 agar pandangan tidak miring
        transform.eulerAngles = new Vector3(rotasiX, rotasiY, 0.0f);

        // 2. Mengatur pergerakan (Jalan pakai WASD atau Panah keyboard)
        float jalanMaju = Input.GetAxis("Vertical") * kecepatanJalan * Time.deltaTime;
        float jalanSamping = Input.GetAxis("Horizontal") * kecepatanJalan * Time.deltaTime;

        transform.Translate(jalanSamping, 0, jalanMaju);
    }
}