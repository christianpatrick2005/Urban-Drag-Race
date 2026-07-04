using UnityEngine;
using UnityEngine.InputSystem; // 1. Tambahkan baris ini

public class MotorController : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Spesifikasi Mesin")]
    public float horsepower;
    public float maxTorque;
    public float weight;    // Dalam KG

    [Header("Simulasi RPM")]
    public float maxRPM;
    public float idleRPM = 1000f; // Batas bawah
    public float currentRPM;      // Nilai yang akan berubah-ubah
    [Tooltip("Kecepatan jarum RPM naik saat digas")]
    public float rpmRiseSpeed = 6000f;
    [Tooltip("Kecepatan jarum RPM turun saat gas dilepas (Makin kecil makin lambat)")]
    public float rpmDropSpeed = 1500f;

    [Header("Torque Curve")]
    [Tooltip("Sumbu X = % RPM (0-1), Sumbu Y = Persentase Torsi yang keluar")]
    public AnimationCurve torqueCurve = AnimationCurve.Linear(0, 0.5f, 1, 1f);

    [Header("Transmisi")]
    public int currentGear = 1;
    public float[] gearRatios = { 0f, 3.2f, 2.1f, 1.5f, 1.2f, 1.0f };
    public float engineBrakingForce = 15f;
    [Tooltip("Batas kecepatan maksimal (km/jam) untuk setiap gigi. Harus sama jumlahnya dengan Gear Ratios.")]
    public float[] gearSpeedLimits = { 0f, 40f, 80f, 110f, 140f, 180f };
    private bool isGassing = false;

    [Header("Animasi")]
    public Animator bodyAnimator;

    [Header("Data Status Motor")]
    public MotorStatsData motorStatsData;

    [Header("Audio")]
    public AudioClip GearShifting;
    private AudioSource sfxSource;

    public bool isRaceStarted = false;

    void Start()
    {
        int ecuLvl = DataManager.GetECULevel();

        // --- BACA DATA DARI SCRIPTABLE OBJECT ---
        if (motorStatsData != null)
        {
            // Panggil hitung ulang sekali untuk memastikan data fresh dari DataManager
            motorStatsData.HitungUlangStatus(DataManager.GetEngineLevel(), DataManager.GetWeightLevel(), ecuLvl);

            // Terapkan hasil hitungan ke variabel motor
            horsepower = motorStatsData.horsepower;
            maxTorque = motorStatsData.maxTorque;
            weight = motorStatsData.weight;
            maxRPM = motorStatsData.maxRPM;
        }
        else
        {
            Debug.LogError("File MotorStatsData belum dimasukkan ke inspector MotorController!");
        }

        // --- EFEK ECU UNTUK LIMIT GIGI (Tetap dipertahankan) ---
        for (int i = 0; i < gearSpeedLimits.Length; i++)
        {
            if (gearSpeedLimits[i] > 0)
            {
                gearSpeedLimits[i] += (ecuLvl * 10f);
            }
        }

        rb.mass = weight / 10f;
        currentRPM = idleRPM;

        sfxSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 2. Gunakan pengecekan Keyboard.current dari New Input System
        if (Keyboard.current != null)
        {
            isGassing = Keyboard.current.spaceKey.isPressed;

            if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                ShiftUp();
            }
        }

        // LOGIKA RPM: Menggunakan idleRPM sebagai batas bawah (floor)
        float targetRPM = isGassing ? maxRPM : idleRPM;
        float currentSpeedRpm = isGassing ? rpmRiseSpeed : rpmDropSpeed;

        currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, currentSpeedRpm * Time.deltaTime);

        // Clamp memastikan currentRPM tidak akan pernah menyentuh angka 0
        currentRPM = Mathf.Clamp(currentRPM, idleRPM, maxRPM);

        // Mencegah error jika Animator belum dimasukkan
        if (bodyAnimator != null)
        {
            // Cek apakah motor sedang melaju nyata secara fisik (kecepatan sumbu X lebih dari 0.1)
            // Catatan: Gunakan linearVelocity (Unity 6) atau velocity (Unity lama)
            bool motorBerjalan = Mathf.Abs(rb.linearVelocity.x) > 0.1f;

            // Kirim status tersebut ke Animator
            bodyAnimator.SetBool("isMoving", motorBerjalan);
        }
    }

    void FixedUpdate()
    {
        // Hitung kecepatan saat ini dalam km/jam untuk pengecekan batas
        float currentSpeedKmH = rb.linearVelocity.x * 3.6f;

        if (isGassing && currentGear > 0 && isRaceStarted)
        {
            /// CEK BATAS KECEPATAN: Hanya tambah tenaga jika belum lewat batas gigi saat ini
            if (currentSpeedKmH < gearSpeedLimits[currentGear])
            {
                float rpmPercent = currentRPM / maxRPM;
                float curveFactor = torqueCurve.Evaluate(rpmPercent);
                float engineForce = (maxTorque * curveFactor) + (horsepower * rpmPercent);
                float finalPush = engineForce * gearRatios[currentGear];

                rb.AddForce(Vector2.right * finalPush, ForceMode2D.Force);
            }
            else
            {
                // Jika sudah mentok batas kecepatan gigi, motor tidak bertambah kencang
                // Ini memaksa pemain untuk Shift Up (oper gigi)
                rb.linearVelocity = new Vector2(gearSpeedLimits[currentGear] / 3.6f, rb.linearVelocity.y);
            }
        }
        else if (!isGassing && rb.linearVelocity.x > 0.1f)
        {
            // PERBAIKAN KECEPATAN: Engine Braking
            // Memberikan gaya dorong ke belakang (kiri) saat gas dilepas agar motor melambat
            rb.AddForce(Vector2.left * engineBrakingForce, ForceMode2D.Force);
        }

    }

    public void ShiftUp()
    {
        if (sfxSource != null && GearShifting != null)
        {
            sfxSource.PlayOneShot(GearShifting);
        }

        if (currentGear < gearRatios.Length - 1)
        {
            currentGear++;
            currentRPM *= 0.7f;
        }
    }
}