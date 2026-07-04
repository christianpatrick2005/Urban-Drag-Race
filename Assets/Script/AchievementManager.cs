using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AchievementManager : MonoBehaviour
{
    [Header("Panel Utama Achievement")]
    [Tooltip("Masukkan GameObject AchievementLayout ke sini")]
    public GameObject achievementLayout;

    [Header("Tombol Achievement")]
    [Tooltip("Masukkan GameObject BtnAchievement1 ke sini")]
    public GameObject btnAchievement1;
    [Tooltip("Masukkan GameObject BtnAchievement2 ke sini")]
    public GameObject btnAchievement2;

    [Header("Panel Info Achievement")]
    [Tooltip("Masukkan GameObject AchievementInfo ke sini")]
    public GameObject achievementInfoPanel;
    [Tooltip("Masukkan Image di dalam AchievementInfo ke sini")]
    public Image achievementInfoImage;
    [Tooltip("Masukkan Text di dalam AchievementInfo ke sini")]
    public TextMeshProUGUI achievementInfoText;

    [Header("Data Achievement 1 - Selesaikan Map Pertama")]
    [Tooltip("Gambar/Icon untuk Achievement 1")]
    public Sprite achievement1Image;
    [Tooltip("Judul Achievement 1")]
    public string achievement1Judul = "Pembalap Pemula";
    [Tooltip("Deskripsi Achievement 1")]
    [TextArea]
    public string achievement1Deskripsi = "Berhasil menyelesaikan map pertama!";

    [Header("Data Achievement 2 - Selesaikan Semua Map")]
    [Tooltip("Gambar/Icon untuk Achievement 2")]
    public Sprite achievement2Image;
    [Tooltip("Judul Achievement 2")]
    public string achievement2Judul = "Raja Jalanan";
    [Tooltip("Deskripsi Achievement 2")]
    [TextArea]
    public string achievement2Deskripsi = "Berhasil menyelesaikan seluruh map dalam game!";

    [Header("Visual Status Terkunci")]
    [Tooltip("Gambar yang ditampilkan jika achievement belum terbuka")]
    public Sprite lockedImage;

    [Header("Notifikasi Achievement")]
    [Tooltip("Masukkan RectTransform dari GameObject AchievementNotif ke sini")]
    public RectTransform achievementNotif;
    [Tooltip("Masukkan komponen Image di dalam AchievementNotif ke sini")]
    public Image notifImage;
    [Tooltip("Posisi X saat notifikasi tersembunyi (di luar layar kiri, misal: -600)")]
    public float posisiSembunyi = -600f;
    [Tooltip("Posisi X saat notifikasi tampil (di dalam layar, misal: 0)")]
    public float posisiTampil = 0f;
    [Tooltip("Kecepatan animasi slide (semakin besar semakin cepat)")]
    public float kecepatanSlide = 5f;
    [Tooltip("Durasi notifikasi tampil di layar (detik)")]
    public float durasiNotif = 4f;

    void Start()
    {
        // Sembunyikan panel achievement di awal
        if (achievementLayout != null)
            achievementLayout.SetActive(false);

        if (achievementInfoPanel != null)
            achievementInfoPanel.SetActive(false);

        // Posisikan notif di luar layar (kiri)
        if (achievementNotif != null)
        {
            Vector2 pos = achievementNotif.anchoredPosition;
            pos.x = posisiSembunyi;
            achievementNotif.anchoredPosition = pos;
        }

        // Cek apakah ada achievement baru yang belum dinotifikasi
        StartCoroutine(CekDanTampilkanNotifikasi());
    }

    /// <summary>
    /// Mengecek achievement yang baru terbuka dan belum pernah dinotifikasi,
    /// lalu menampilkan notifikasi slide-in untuk masing-masing secara berurutan.
    /// </summary>
    private IEnumerator CekDanTampilkanNotifikasi()
    {
        // Tunggu sebentar agar scene siap
        yield return new WaitForSeconds(0.5f);

        // Cek Achievement 1
        if (DataManager.GetAchievement1Unlocked() && !DataManager.ApakahAchievement1SudahDinotif())
        {
            yield return StartCoroutine(TampilkanNotifSlide(achievement1Image));
            DataManager.TandaiAchievement1Dinotif();
        }

        // Cek Achievement 2
        if (DataManager.GetAchievement2Unlocked() && !DataManager.ApakahAchievement2SudahDinotif())
        {
            // Jeda antar notifikasi jika keduanya baru terbuka
            yield return new WaitForSeconds(0.5f);
            yield return StartCoroutine(TampilkanNotifSlide(achievement2Image));
            DataManager.TandaiAchievement2Dinotif();
        }
    }

    /// <summary>
    /// Animasi slide-in notifikasi: masuk dari luar layar, tampil selama durasiNotif detik, lalu slide-out kembali.
    /// </summary>
    private IEnumerator TampilkanNotifSlide(Sprite gambarAchievement)
    {
        if (achievementNotif == null) yield break;

        // Set gambar achievement di notifikasi
        if (notifImage != null)
            notifImage.sprite = gambarAchievement;

        // --- SLIDE IN (dari kiri) ---
        Vector2 posAwal = achievementNotif.anchoredPosition;
        posAwal.x = posisiSembunyi;
        achievementNotif.anchoredPosition = posAwal;

        while (Mathf.Abs(achievementNotif.anchoredPosition.x - posisiTampil) > 0.5f)
        {
            Vector2 pos = achievementNotif.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, posisiTampil, Time.deltaTime * kecepatanSlide);
            achievementNotif.anchoredPosition = pos;
            yield return null;
        }

        // Snap ke posisi tepat
        Vector2 posFinal = achievementNotif.anchoredPosition;
        posFinal.x = posisiTampil;
        achievementNotif.anchoredPosition = posFinal;

        // --- TUNGGU ---
        yield return new WaitForSeconds(durasiNotif);

        // --- SLIDE OUT (kembali ke kiri) ---
        while (Mathf.Abs(achievementNotif.anchoredPosition.x - posisiSembunyi) > 0.5f)
        {
            Vector2 pos = achievementNotif.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, posisiSembunyi, Time.deltaTime * kecepatanSlide);
            achievementNotif.anchoredPosition = pos;
            yield return null;
        }

        // Snap ke posisi tersembunyi
        Vector2 posHidden = achievementNotif.anchoredPosition;
        posHidden.x = posisiSembunyi;
        achievementNotif.anchoredPosition = posHidden;
    }

    /// <summary>
    /// Dipanggil oleh BtnAchievement di SecondaryMenu untuk membuka layout achievement
    /// </summary>
    public void BukaAchievementLayout()
    {
        if (achievementLayout != null)
        {
            achievementLayout.SetActive(true);
            btnAchievement1.SetActive(true);
            btnAchievement2.SetActive(true);
            UpdateTampilanTombolAchievement();
        }

        // Sembunyikan info panel saat pertama kali buka
        if (achievementInfoPanel != null)
            achievementInfoPanel.SetActive(false);
    }

    /// <summary>
    /// Dipanggil oleh BtnExit di dalam AchievementLayout
    /// </summary>
    public void TutupAchievementLayout()
    {
        if (achievementLayout != null)
            achievementLayout.SetActive(false);

        if (achievementInfoPanel != null)
            achievementInfoPanel.SetActive(false);
    }

    /// <summary>
    /// Dipanggil oleh BtnAchievement1 di dalam AchievementLayout
    /// </summary>
    public void TampilkanInfoAchievement1()
    {
        btnAchievement1.SetActive(false);
        btnAchievement2.SetActive(false);
        bool terbuka = DataManager.GetAchievement1Unlocked();
        TampilkanDetailAchievement(
            terbuka,
            achievement1Image,
            achievement1Judul,
            achievement1Deskripsi
        );
    }

    /// <summary>
    /// Dipanggil oleh BtnAchievement2 di dalam AchievementLayout
    /// </summary>
    public void TampilkanInfoAchievement2()
    {
        btnAchievement1.SetActive(false);
        btnAchievement2.SetActive(false);
        bool terbuka = DataManager.GetAchievement2Unlocked();
        TampilkanDetailAchievement(
            terbuka,
            achievement2Image,
            achievement2Judul,
            achievement2Deskripsi
        );
    }

    /// <summary>
    /// Menampilkan detail achievement di panel AchievementInfo
    /// </summary>
    private void TampilkanDetailAchievement(bool terbuka, Sprite gambar, string judul, string deskripsi)
    {
        if (achievementInfoPanel != null)
            achievementInfoPanel.SetActive(true);

        if (terbuka)
        {
            // Achievement sudah terbuka - tampilkan info lengkap
            if (achievementInfoImage != null)
                achievementInfoImage.sprite = gambar;

            if (achievementInfoText != null)
                achievementInfoText.text = judul + "\n\n" + deskripsi;
        }
        else
        {
            // Achievement masih terkunci - tampilkan gambar terkunci
            if (achievementInfoImage != null)
                achievementInfoImage.sprite = (lockedImage != null) ? lockedImage : gambar;

            if (achievementInfoText != null)
                achievementInfoText.text = judul + "\n\n" + deskripsi;
        }
    }

    /// <summary>
    /// Memperbarui tampilan visual tombol achievement berdasarkan status
    /// </summary>
    private void UpdateTampilanTombolAchievement()
    {
        // Update gambar BtnAchievement1
        if (btnAchievement1 != null)
        {
            Image img1 = btnAchievement1.GetComponent<Image>();
            if (img1 != null)
                img1.sprite = DataManager.GetAchievement1Unlocked() ? achievement1Image : lockedImage;
        }

        // Update gambar BtnAchievement2
        if (btnAchievement2 != null)
        {
            Image img2 = btnAchievement2.GetComponent<Image>();
            if (img2 != null)
                img2.sprite = DataManager.GetAchievement2Unlocked() ? achievement2Image : lockedImage;
        }
    }
}
