using UnityEngine;

public class EnemyMotorMaticController : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Spesifikasi Mesin (Setelan Motor Matic)")]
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

    [Header("Kecerdasan Buatan (AI)")]
    public bool isRaceStarted = false; // Ubah ini jadi True saat lampu hijau (GO!)
    
    [Header("Batas Kecepatan (Fisika Realistis)")]
    [Tooltip("Hambatan angin. Semakin besar, semakin sulit mencapai top speed (Saran: 0.02f)")]
    public float dragCoefficient = 0.02f;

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
        float velocityX = rb.linearVelocity.x;
        float currentSpeedKmH = velocityX * 3.6f;

        // 1. Gaya Dorong Mesin (Gas)
        if (isRaceStarted)
        {
            float rpmPercent = currentRPM / maxRPM;
            float curveFactor = torqueCurve.Evaluate(rpmPercent);
            
            // Tenaga yang dihasilkan mesin berdasarkan RPM dan Torsi
            float engineForce = (maxTorque * curveFactor) + (horsepower * rpmPercent);
            
            rb.AddForce(Vector2.right * engineForce, ForceMode2D.Force);
        }

        // 2. Hambatan Angin (Aerodynamic Drag) - Berlaku saat motor melaju
        // Rumus fisika nyata: Drag meningkat secara kuadratik terhadap kecepatan (v^2)
        if (velocityX > 0.1f)
        {
            float aeroDragForce = dragCoefficient * (velocityX * velocityX);
            rb.AddForce(Vector2.left * aeroDragForce, ForceMode2D.Force);
        }

        // 3. Engine Braking (Saat gas dilepas)
        if (!isRaceStarted && velocityX > 0.1f)
        {
            rb.AddForce(Vector2.left * engineBrakingForce, ForceMode2D.Force);
        }
    }
}
