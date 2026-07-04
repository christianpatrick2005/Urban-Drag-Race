using UnityEngine;
using TMPro;
using System.Collections; // Untuk text peringatan pemenang

public class RaceManager : MonoBehaviour
{
    [Header("Referensi Motor (Fisik)")]
    public MotorController playerMotor;
    [Tooltip("Masukkan GameObject Musuh ke sini (Mendukung script Manual maupun Matic)")]
    public GameObject enemyMotor;
    [Tooltip("Jarak dari start ke finish di dunia Unity (misal: 300 unit)")]
    public float jarakBalapan = 300f;
    private float startPosX;

    [Header("Referensi UI (Racing Line)")]
    public Transform playerIcon; // Lingkaran Player
    public Transform enemyIcon;  // Lingkaran Musuh
    [Tooltip("Posisi titik awal (kiri) di Racing Line")]
    public Transform visualStartPoint;
    [Tooltip("Posisi titik akhir (kanan) di Racing Line")]
    public Transform visualEndPoint;

    [Header("Panel Kemenangan")]
    public GameObject panelPemenang;
    public TextMeshProUGUI textPemenang;
    public TextMeshProUGUI textPendapatan;
    public int hadiahMenang = 800;
    public int hadiahKalah = 100;

    [Header("UI: Hitungan Mundur")]
    public TextMeshProUGUI countdownText;

    private bool isRaceFinished = false;
    private bool isRaceStarted = false;

    void Start()
    {
        // Simpan titik awal X motor saat balapan dimulai
        if (playerMotor != null)
        {
            startPosX = playerMotor.transform.position.x;
            playerMotor.isRaceStarted = false;
        }

        if (enemyMotor != null)
        {
            SetEnemyRaceState(false); // Kunci motor musuh
        }

        if (panelPemenang != null) panelPemenang.SetActive(false);

        // 2. Mulai Hitungan Mundur
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        countdownText.gameObject.SetActive(true);

        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "GO!";

        // Lepas kunci motor
        if (playerMotor != null) playerMotor.isRaceStarted = true;
        if (enemyMotor != null) SetEnemyRaceState(true);

        isRaceStarted = true; // Tandai bahwa balapan sedang berlangsung

        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Jika balapan sudah selesai atau motor belum diisi, hentikan kalkulasi
        if (!isRaceStarted || isRaceFinished || playerMotor == null || enemyMotor == null) return;

        // 1. Hitung persentase jarak (0.0 = Start, 1.0 = Finish)
        float playerProgress = (playerMotor.transform.position.x - startPosX) / jarakBalapan;
        float enemyProgress = (enemyMotor.transform.position.x - startPosX) / jarakBalapan;

        // Kunci nilai agar tidak lebih dari 100%
        playerProgress = Mathf.Clamp01(playerProgress);
        enemyProgress = Mathf.Clamp01(enemyProgress);

        // 2. Gerakkan Lingkaran di Racing Line menggunakan Lerp
        playerIcon.position = Vector3.Lerp(visualStartPoint.position, visualEndPoint.position, playerProgress);
        enemyIcon.position = Vector3.Lerp(visualStartPoint.position, visualEndPoint.position, enemyProgress);

        // 3. Cek Siapa yang Mencapai Garis Finis (Progress = 1)
        if (playerProgress >= 1f)
        {
            SelesaikanBalapan("ANDA MENANG!", hadiahMenang);
        }
        else if (enemyProgress >= 1f)
        {
            SelesaikanBalapan("ANDA KALAH!", hadiahKalah);
        }
    }

    void SelesaikanBalapan(string pesan, int koinYangDidapat)
    {
        isRaceFinished = true;
        isRaceStarted = false;

        DataManager.AddCoins(koinYangDidapat);

        // Jika MENANG, tandai map ini sebagai selesai dan cek achievement
        if (pesan == "ANDA MENANG!")
        {
            string namaMapSaatIni = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            DataManager.TandaiMapSelesai(namaMapSaatIni);
            DataManager.CekDanBukaAchievement1();
            DataManager.CekDanBukaAchievement2();
        }


        if (panelPemenang != null)
        {
            panelPemenang.SetActive(true);
            if (textPemenang != null) textPemenang.text = pesan;

            if (textPendapatan != null)
            {
                textPendapatan.text = koinYangDidapat.ToString();
            }
        }

        if (enemyMotor != null) SetEnemyRaceState(false);
        if (playerMotor != null) playerMotor.isRaceStarted = false;
    }

    void SetEnemyRaceState(bool state)
    {
        if (enemyMotor == null) return;

        // Coba cari script manual
        var manualAI = enemyMotor.GetComponent<EnemyMotorController>();
        if (manualAI != null) manualAI.isRaceStarted = state;

        // Coba cari script matic
        var maticAI = enemyMotor.GetComponent<EnemyMotorMaticController>();
        if (maticAI != null) maticAI.isRaceStarted = state;
    }
}