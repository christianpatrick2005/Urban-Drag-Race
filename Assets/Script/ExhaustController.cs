using UnityEngine;

public class ExhaustController : MonoBehaviour
{
    [Header("Referensi")]
    public ParticleSystem exhaustParticles;
    public MotorController motor; // Referensi ke script mesin utama
    public EnemyMotorController enemyMotor; // Referensi ke script mesin musuh (jika ada)

    [Header("Pengaturan Asap (Idle vs Max)")]
    public float idleEmissionRate = 5f;   // Jumlah asap saat idle
    public float maxEmissionRate = 50f;   // Jumlah asap saat gas pol

    public float idleSpeed = 1f;          // Kecepatan semburan saat idle
    public float maxSpeed = 5f;           // Kecepatan semburan saat gas pol

    void Start()
    {
        if (exhaustParticles == null) exhaustParticles = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (motor == null) return;

        // menghitung persentase RPM (0.0 sampai 1.0)
        float rpmPercent = (motor.currentRPM - motor.idleRPM) / (motor.maxRPM - motor.idleRPM);
        // Memastikan nilainya tidak keluar batas
        rpmPercent = Mathf.Clamp01(rpmPercent);

        // Mengubah jumlah asap (Emission Rate) menggunakan Lerp
        var emission = exhaustParticles.emission;
        emission.rateOverTime = Mathf.Lerp(idleEmissionRate, maxEmissionRate, rpmPercent);

        // 3. Ubah kecepatan semburan asap (Start Speed) menggunakan Lerp
        var main = exhaustParticles.main;
        main.startSpeed = Mathf.Lerp(idleSpeed, maxSpeed, rpmPercent);
    }
}