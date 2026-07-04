using UnityEngine;

public class WheelRotation : MonoBehaviour
{
    [Header("Referensi")]
    [Tooltip("Masukkan Rigidbody2D milik badan motor ke sini")]
    public Rigidbody2D motorRb;

    [Header("Pengaturan Putaran")]
    [Tooltip("Besarkan angka ini jika putaran roda terlihat kurang cepat")]
    public float rotationMultiplier = 50f;

    void Update()
    {
        if (motorRb == null) return;

        // Ambil kecepatan nyata dari motor di sumbu X
        // Catatan: Pada Unity 6, rb.velocity terkadang direkomendasikan menggunakan rb.linearVelocity
        float currentSpeed = motorRb.linearVelocity.x;

        // Putar roda pada sumbu Z. 
        // Kita gunakan minus (-) agar putarannya searah jarum jam (maju ke kanan).
        transform.Rotate(0f, 0f, -currentSpeed * rotationMultiplier * Time.deltaTime);
    }
}