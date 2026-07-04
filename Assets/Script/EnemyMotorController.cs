using UnityEngine;

public class EnemyMotorController : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Spesifikasi Mesin (Setelan GSX-R150)")]
    public float horsepower = 19f;
    public float maxTorque = 14f;
    public float weight = 131f;

    [Header("Simulasi RPM")]
    public float maxRPM = 13000f;
    public float idleRPM = 1500f;
    public float currentRPM;
    public float rpmRiseSpeed = 7000f; // Mesin sport naik RPM lebih cepat
    public float rpmDropSpeed = 2000f;

    [Header("Torque Curve")]
    public AnimationCurve torqueCurve = AnimationCurve.Linear(0, 0.5f, 1, 1f);

    [Header("Transmisi & Batas Kecepatan")]
    public int currentGear = 1;
    // Rasio gigi GSX rapat di gigi 1-4, memanjang di 5-6
    public float[] gearRatios = { 0f, 2.9f, 2.0f, 1.5f, 1.2f, 1.0f, 0.9f };
    // Top speed estimasi per gigi (km/h)
    public float[] gearSpeedLimits = { 0f, 48f, 75f, 105f, 128f, 145f, 160f };

    [Header("Kecerdasan Buatan (AI)")]
    public bool isRaceStarted = false; // Ubah ini jadi True saat lampu hijau (GO!)
    [Tooltip("Di RPM berapa musuh akan oper gigi (Saran: 11000 untuk GSX)")]
    public float optimalShiftRPM = 11000f;
    [Tooltip("Waktu jeda (detik) saat AI oper gigi agar tidak terlalu sempurna seperti robot")]
    public float shiftDelay = 0.2f;
    private float shiftTimer = 0f;

    [Header("Rem & Hambatan")]
    public float engineBrakingForce = 10f; // Lebih minim hambatan dibanding bebek

    [Header("Animasi")]
    public Animator bodyAnimator;

    void Start()
    {
        rb.mass = weight / 10f;
        currentRPM = idleRPM;
    }

    void Update()
    {
        // 1. Logika Gas Otomatis (AI)
        bool isGassing = false;

        if (isRaceStarted )
        {
            isGassing = true;

            // Timer jeda oper gigi
            if (shiftTimer > 0)
            {
                shiftTimer -= Time.deltaTime;
                isGassing = false; // Lepas gas sebentar saat ngoper (realistis)
            }
            // Logika Otomatis Oper Gigi (Auto-Shift)
            else if (currentRPM >= optimalShiftRPM && currentGear < gearRatios.Length - 1)
            {
                ShiftUp();
            }
        }

        // 2. Logika Putaran RPM
        float targetRPM = isGassing ? maxRPM : idleRPM;
        float currentSpeedRpm = isGassing ? rpmRiseSpeed : rpmDropSpeed;

        currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, currentSpeedRpm * Time.deltaTime);
        currentRPM = Mathf.Clamp(currentRPM, idleRPM, maxRPM);

        // 3. Update Animasi Body
        if (bodyAnimator != null)
        {
            bool motorBerjalan = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
            bodyAnimator.SetBool("isMoving", motorBerjalan);
        }
    }

    void FixedUpdate()
    {
        float currentSpeedKmH = rb.linearVelocity.x * 3.6f;

        // Hanya gas jika balapan dimulai dan tidak sedang jeda ngoper
        if (isRaceStarted && shiftTimer <= 0 && currentGear > 0)
        {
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
                rb.linearVelocity = new Vector2(gearSpeedLimits[currentGear] / 3.6f, rb.linearVelocity.y);
            }
        }
        else if (!isRaceStarted && rb.linearVelocity.x > 0.1f)
        {
            rb.AddForce(Vector2.left * engineBrakingForce, ForceMode2D.Force);
        }
    }

    public void ShiftUp()
    {
        if (currentGear < gearRatios.Length - 1)
        {
            currentGear++;
            currentRPM *= 0.65f; // RPM drop sedikit lebih dalam karena jeda
            shiftTimer = shiftDelay; // Beri jeda/delay oper gigi
        }
    }
}