using UnityEngine;
using UnityEngine.UI; // Wajib untuk mengakses komponen UI bawaan
using TMPro; // Gunakan ini jika Anda memakai TextMeshPro untuk angka (sangat disarankan)

public class DashboardController : MonoBehaviour
{
    [Header("Referensi Sistem")]
    [Tooltip("Masukkan objek Motor yang memiliki script MotorController")]
    public MotorController motor;

    [Header("Referensi UI")]
    [Tooltip("Masukkan objek Image RPM (yang sudah diatur jadi Filled)")]
    public Image rpmBar;

    [Tooltip("Masukkan objek Text angka kecepatan")]
    public TextMeshProUGUI speedText;

    [Tooltip("Masukkan objek Text angka gigi")]
    public TextMeshProUGUI gearText;

    public Animator RPMalert;

    void Update()
    {
        if (motor == null) return;

        UpdateRPMBar();
        UpdateGearText();
        UpdateSpeedText();
    }

    void UpdateRPMBar()
    {
        if (rpmBar != null)
        {
            // Opsi 1: Hitung dari 0 sampai Max RPM
             float rpmPercent = motor.currentRPM / motor.maxRPM;

            // Pastikan nilainya tidak tembus di bawah 0 atau di atas 1
            rpmPercent = Mathf.Clamp01(rpmPercent);

            // Terapkan persentase tersebut ke panjang balok UI
            rpmBar.fillAmount = rpmPercent;

            // Tampilkan alert jika RPM sudah mendekati batas maksimal (misal di atas 90%)
            if (RPMalert != null)
            {
                RPMalert.SetBool("isFull", rpmPercent > 0.78f);
            }
        }
    }

    void UpdateGearText()
    {
        if (gearText != null)
        {
            // Jika gigi 0, tampilkan "N" (Netral). Jika tidak, tampilkan angka giginya.
            if (motor.currentGear == 0)
                gearText.text = "N";
            else
                gearText.text = motor.currentGear.ToString();
        }
    }

    void UpdateSpeedText()
    {
        if (speedText != null && motor.rb != null)
        {
            // Ambil kecepatan sumbu X dari fisika motor
            // Dikali 3.6f untuk mengubah dari satuan Unity (meter/detik) menjadi km/jam
            float speedKmH = motor.rb.linearVelocity.x * 3.6f;

            // Bulatkan ke angka terdekat agar tidak ada desimal koma di UI
            speedText.text = Mathf.RoundToInt(speedKmH).ToString();
        }
    }
}