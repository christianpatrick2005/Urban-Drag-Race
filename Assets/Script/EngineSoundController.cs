using UnityEngine;

public class EngineSoundController : MonoBehaviour
{
    [Header("Referensi Motor (Isi Salah Satu Saja)")]
    [Tooltip("Masukkan script MotorController ke sini JIKA INI MOTOR PLAYER")]
    public MotorController playerMotor;
    [Tooltip("Masukkan script EnemyMotorController ke sini JIKA INI MOTOR MUSUH")]
    public EnemyMotorController enemyMotor;

    [Header("Referensi Audio")]
    public AudioSource engineAudio;

    [Header("Referensi Suara Knalpot (Khusus Player)")]
    public AudioClip originalSound;
    public AudioClip nonOriginalSound;

    [Header("Pengaturan Suara (Pitch)")]
    public float minPitch = 1.0f;
    public float maxPitch = 3.0f;

    void Start()
    {
        if (engineAudio == null) engineAudio = GetComponent<AudioSource>();

        // Cek modifikasi knalpot khusus untuk Player
        if (playerMotor != null)
        {
            int knalpotID = DataManager.GetKnalpotID();
            if (knalpotID != 0) // Jika knalpot non-original
            {
                if (nonOriginalSound != null)
                {
                    engineAudio.clip = nonOriginalSound;
                    engineAudio.Play();
                }
                minPitch = 0.2f;
                maxPitch = 2f;
            }
            else // Jika knalpot original
            {
                if (originalSound != null)
                {
                    engineAudio.clip = originalSound;
                    engineAudio.Play();
                }
            }
        }
    }

    void Update()
    {
        if (engineAudio == null) return;

        // Siapkan variabel penampung sementara
        float currentRPM = 0f;
        float idleRPM = 0f;
        float maxRPM = 1f; // Diisi 1 agar tidak error pembagian nol

        // Cek apakah ini motor Player
        if (playerMotor != null)
        {
            currentRPM = playerMotor.currentRPM;
            idleRPM = playerMotor.idleRPM;
            maxRPM = playerMotor.maxRPM;
        }
        // Cek apakah ini motor Musuh
        else if (enemyMotor != null)
        {
            currentRPM = enemyMotor.currentRPM;
            idleRPM = enemyMotor.idleRPM;
            maxRPM = enemyMotor.maxRPM;
        }
        else
        {
            // Jika kedua kotak kosong, hentikan proses
            return;
        }

        // 1. Hitung persentase RPM
        float rpmPercent = (currentRPM - idleRPM) / (maxRPM - idleRPM);
        rpmPercent = Mathf.Clamp01(rpmPercent);

        // 2. Ubah Pitch
        engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, rpmPercent);
    }
}