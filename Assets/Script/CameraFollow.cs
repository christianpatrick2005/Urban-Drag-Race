using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Target")]
    [Tooltip("Masukkan GameObject motor pemain ke sini")]
    public Transform target;

    [Header("Pengaturan Posisi")]
    [Tooltip("Geser X untuk menempatkan motor di kiri/kanan layar. Z harus minus (misal -10).")]
    public Vector3 offset = new Vector3(6f, 0f, -10f);

    [Header("Pengaturan Pergerakan")]
    [Range(1f, 15f)]
    [Tooltip("Semakin besar angkanya, kamera semakin kaku menempel. Semakin kecil, semakin berayun halus.")]
    public float smoothFactor = 8f;

    [Tooltip("Centang ini agar X selalu menempel sempurna (wajib untuk drag race kecepatan tinggi)")]
    public bool strictXFollow = true;

    [Header("Pengunci Ketinggian")]
    [Tooltip("Centang agar kamera tidak ikut naik-turun jika suspensi motor mengayun")]
    public bool lockYPosition = true;

    private float initialY;

    void Start()
    {
        // Simpan posisi ketinggian awal kamera agar tetap stabil
        initialY = transform.position.y;
    }

    // Menggunakan LateUpdate sangat penting untuk kamera agar tidak terjadi pergerakan patah-patah (jitter)
    // karena kamera bergerak SETELAH motor selesai bergerak di fungsi Update/FixedUpdate.
    void LateUpdate()
    {
        if (target == null) return;

        // Hitung posisi yang seharusnya dituju oleh kamera
        Vector3 targetPosition = target.position + offset;

        // Jika Y dikunci, paksa target Y kembali ke ketinggian awal kamera
        if (lockYPosition)
        {
            targetPosition.y = initialY;
        }

        if (strictXFollow)
        {
            // Sumbu X menempel instan (tidak akan tertinggal)
            // Sumbu Y tetap mulus agar jika motor wheelie, kamera tidak pusing
            Vector3 smoothedY = Vector3.Lerp(transform.position, targetPosition, smoothFactor * Time.deltaTime);
            transform.position = new Vector3(targetPosition.x, smoothedY.y, targetPosition.z);
        }
        else
        {
            // Mode lama (kamera bisa tertinggal jika motor terlalu cepat)
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothFactor * Time.deltaTime);
        }
    }
}