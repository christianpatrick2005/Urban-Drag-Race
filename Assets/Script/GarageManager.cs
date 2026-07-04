using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GarageManager : MonoBehaviour
{
    [Header("Pengaturan UI Panel")]
    [Tooltip("Masukkan GameObject NonModBtn ke sini")]
    public GameObject nonModPanel;
    [Tooltip("Masukkan GameObject ModBtn ke sini")]
    public GameObject modPanel;
    public GameObject UpgradePanel;
    public GameObject layout;
    public GameObject engineUpgradeLayout;
    public GameObject weightDownLayout;
    public GameObject remapEccuLayout;
    public GameObject BtnPaint;
    public GameObject BtnSwing;
    public GameObject Btnwheels;
    public GameObject BtnExhaust;
    public GameObject AchievementLayout;
    public AudioSource audioSource;
    public AudioClip CoinSound;
    public AudioClip equipSound;

    [Header("Panel Modifikasi Visual")]
    [Tooltip("Masukkan GameObject MotorPaint ke sini")]
    public GameObject paintPanel;
    [Tooltip("Masukkan GameObject SwingArm ke sini")]
    public GameObject swingArmPanel;
    [Tooltip("Masukkan GameObject Wheels ke sini")]
    public GameObject wheelsPanel;
    [Tooltip("Masukkan GameObject Exhaust ke sini")]
    public GameObject exhaustPanel;

    public TextMeshProUGUI HorsePowerText;
    public TextMeshProUGUI TorqueText;
    public TextMeshProUGUI WeightText;
    public TextMeshProUGUI MaxRPM;

    public TextMeshProUGUI textTotalKoin;

    [Header("Sistem Buy & Equip Panel (BARU)")]
    public GameObject buyModPanel;
    public Image modImagePreview;
    public TextMeshProUGUI textNamaMod;
    public TextMeshProUGUI textHargaMod;
    public GameObject btnEquip;
    public GameObject btnPay;

    [Header("Harga Modifikasi Visual")]
    [Tooltip("Harga untuk setiap item modifikasi visual. Index 0 biarkan 0 (Original).")]
    public int[] hargaBody = { 0, 100, 100, 150, 200 };
    public int[] hargaSwingArm = { 0, 200, 250, 300, 400 };
    public int[] hargaVelg = { 0, 150, 200, 200, 300 };
    public int[] hargaKnalpot = { 0, 300, 500, 800 };

    [Header("UI Upgrade Level & Harga")]
    public TextMeshProUGUI txtLvlEngine;
    public TextMeshProUGUI txtHargaEngine;
    public TextMeshProUGUI txtLvlWeight;
    public TextMeshProUGUI txtHargaWeight;
    public TextMeshProUGUI txtLvlECU;
    public TextMeshProUGUI txtHargaECU;

    [Header("Pengaturan Batas Upgrade")]
    public int maxLevelUpgrade = 5; // Batas mentok level
    public int hargaDasarUpgrade = 500; // Harga level 1
    public int kelipatanHarga = 200; // Kenaikan harga per level (Misal: 500, 700, 900)

    [Header("Referensi Part Motor di Layar")]
    public SpriteRenderer bodyRenderer;
    public SpriteRenderer knalpotRenderer;
    public SpriteRenderer velgDepanRenderer;
    public SpriteRenderer velgBelakangRenderer;
    public SpriteRenderer swingArmRenderer;

    [Header("Daftar Gambar (Database Modifikasi)")]
    public Sprite[] daftarBody;
    public Sprite[] daftarKnalpot;
    public Sprite[] daftarVelgDepan;
    public Sprite[] daftarVelgBelakang;
    public Sprite[] daftarSwingArm;

    public MotorStatsData motorStatsData;

    // Variabel Penyimpan Status Sementara (Saat memilih barang)
    private string kategoriPilihanAktif = "";
    private int idPilihanAktif = 0;
    private int hargaPilihanAktif = 0;
    private Sprite spritePilihanAktif;

    void Start()
    {
        KembaliKeMenuUtama();
        if (buyModPanel != null) buyModPanel.SetActive(false); // Sembunyikan panel beli di awal
        // Saat masuk garasi, muat part yang terakhir kali dipakai pemain
        MuatModifikasiTersimpan();
        UpdateUISemuaUpgrade(); // Memuat teks koin dan level di awal
    }

    // 1. Fungsi yang dipanggil saat menekan item di daftar (BtnRed, BtnCarbon, dll)
    public void PilihItemBody(int index) { SiapkanPanelBeli("Body", index, daftarBody, hargaBody); }
    public void PilihItemKnalpot(int index) { SiapkanPanelBeli("Knalpot", index, daftarKnalpot, hargaKnalpot); }
    public void PilihItemVelgDepan(int index) { SiapkanPanelBeli("Velg", index, daftarVelgDepan, hargaVelg); }
    public void PilihItemVelgBelakang(int index) { SiapkanPanelBeli("Velg", index, daftarVelgBelakang, hargaVelg); }
    public void PilihItemSwingArm(int index) { SiapkanPanelBeli("SwingArm", index, daftarSwingArm, hargaSwingArm); }

    // 2. Logika memunculkan pop-up panel BuyModPanel
    private void SiapkanPanelBeli(string kategori, int index, Sprite[] daftarGambar, int[] daftarHarga)
    {
        if (index < 0 || index >= daftarGambar.Length) return;

        BtnExhaust.SetActive(false);
        BtnPaint.SetActive(false);
        BtnSwing.SetActive(false);
        Btnwheels.SetActive(false);
        kategoriPilihanAktif = kategori;
        idPilihanAktif = index;
        spritePilihanAktif = daftarGambar[index];
        // Jika array harga kurang panjang, set default 100 agar tidak error
        hargaPilihanAktif = (index < daftarHarga.Length) ? daftarHarga[index] : 100;

        // Update UI Panel
        buyModPanel.SetActive(true);
        if (modImagePreview != null) modImagePreview.sprite = spritePilihanAktif;
        if (textNamaMod != null) textNamaMod.text = kategori + " Mod " + index;
        if (textHargaMod != null) textHargaMod.text = hargaPilihanAktif.ToString();

        // Cek Kepemilikan
        if (DataManager.CekKepemilikanMod(kategori, index))
        {
            btnEquip.SetActive(true);
            btnPay.SetActive(false);
        }
        else
        {
            btnEquip.SetActive(false);
            btnPay.SetActive(true);
        }
    }

    // 3. Fungsi untuk tombol BtnPay di dalam pop-up
    public void BeliModTerpilih()
    {
        audioSource.PlayOneShot(CoinSound);
        if (DataManager.SpendCoins(hargaPilihanAktif))
        {
            DataManager.BukaKunciMod(kategoriPilihanAktif, idPilihanAktif);
            UpdateUISemuaUpgrade(); // Refresh sisa uang di layar atas

            // Ubah tombol Pay menjadi Equip secara instan
            btnEquip.SetActive(true);
            btnPay.SetActive(false);
        }
    }

    // 4. Fungsi untuk tombol BtnEquip di dalam pop-up
    public void PasangModTerpilih()
    {
        audioSource.PlayOneShot(equipSound);
        switch (kategoriPilihanAktif)
        {
            case "Body":
                bodyRenderer.sprite = spritePilihanAktif;
                DataManager.SaveBody(idPilihanAktif);
                break;
            case "Knalpot":
                knalpotRenderer.sprite = spritePilihanAktif;
                DataManager.SaveKnalpot(idPilihanAktif);
                break;
            case "Velg":
                velgDepanRenderer.sprite = daftarVelgDepan[idPilihanAktif];
                velgBelakangRenderer.sprite = daftarVelgBelakang[idPilihanAktif];
                DataManager.SaveVelgDepan(idPilihanAktif);
                DataManager.SaveVelgBelakang(idPilihanAktif);
                break;
            case "SwingArm":
                swingArmRenderer.sprite = spritePilihanAktif;
                DataManager.SaveSwingArm(idPilihanAktif);
                break;
        }

        buyModPanel.SetActive(false); // Tutup panel pop-up otomatis setelah dipasang
        BtnExhaust.SetActive(true);
        BtnPaint.SetActive(true);
        BtnSwing.SetActive(true);
        Btnwheels.SetActive(true);
    }

    // 5. Fungsi untuk tombol 'X' (BtnExitMod) di dalam pop-up
    public void TutupPanelBeli()
    {
        buyModPanel.SetActive(false);
        BtnExhaust.SetActive(true);
        BtnPaint.SetActive(true);
        BtnSwing.SetActive(true);
        Btnwheels.SetActive(true);
    }

    public void MuatModifikasiTersimpan()
    {
        bodyRenderer.sprite = daftarBody[DataManager.GetBodyID()];
        knalpotRenderer.sprite = daftarKnalpot[DataManager.GetKnalpotID()];
        velgDepanRenderer.sprite = daftarVelgDepan[DataManager.GetVelgDepanID()];
        velgBelakangRenderer.sprite = daftarVelgBelakang[DataManager.GetVelgBelakangID()];
        swingArmRenderer.sprite = daftarSwingArm[DataManager.GetSwingArmID()];
    }

    public void UpdateUISemuaUpgrade()
    {
        // 1. Update koin di layar
        if (textTotalKoin != null) textTotalKoin.text = DataManager.GetTotalCoins().ToString();

        // 2. Ambil data level saat ini
        int lvlEngine = DataManager.GetEngineLevel();
        int lvlWeight = DataManager.GetWeightLevel();
        int lvlECU = DataManager.GetECULevel();

        // 3. Update Teks Level
        if (txtLvlEngine != null) txtLvlEngine.text = lvlEngine.ToString();
        if (txtLvlWeight != null) txtLvlWeight.text = lvlWeight.ToString();
        if (txtLvlECU != null) txtLvlECU.text = lvlECU.ToString();

        // 4. Update Teks Harga (Jika Max, tulis MAX)
        if (txtHargaEngine != null) txtHargaEngine.text = (lvlEngine < maxLevelUpgrade) ? HitungHarga(lvlEngine).ToString() : "MAX";
        if (txtHargaWeight != null) txtHargaWeight.text = (lvlWeight < maxLevelUpgrade) ? HitungHarga(lvlWeight).ToString() : "MAX";
        if (txtHargaECU != null) txtHargaECU.text = (lvlECU < maxLevelUpgrade) ? HitungHarga(lvlECU).ToString() : "MAX";

        UpdateInformasiMotorUI();
    }

    public void UpdateInformasiMotorUI()
    {
        if (motorStatsData != null)
        {
            // Kalkulasi ulang isi file aset berdasarkan level saat ini
            motorStatsData.HitungUlangStatus(DataManager.GetEngineLevel(), DataManager.GetWeightLevel(), DataManager.GetECULevel());

            // Ambil data dari file aset untuk UI
            if (HorsePowerText != null) HorsePowerText.text = motorStatsData.horsepower.ToString("F0");
            if (MaxRPM != null) MaxRPM.text = motorStatsData.maxRPM.ToString("F0");
            if (WeightText != null) WeightText.text = motorStatsData.weight.ToString("F0");
            if (TorqueText != null) TorqueText.text = motorStatsData.maxTorque.ToString("F0");
        }
    }

    private int HitungHarga(int levelSaatIni)
    {
        return hargaDasarUpgrade + (levelSaatIni * kelipatanHarga);
    }

    // SISTEM PENGATURAN PANEL MENU (TOGGLE)
    private void TutupSemuaPanelUpgrade()
    {
        if (layout != null) layout.SetActive(false);
        if (engineUpgradeLayout != null) engineUpgradeLayout.SetActive(false);
        if (weightDownLayout != null) weightDownLayout.SetActive(false);
        if (remapEccuLayout != null) remapEccuLayout.SetActive(false);
    }

    private void TutupSemuaPanelVisual()
    {
        if (paintPanel != null) paintPanel.SetActive(false);
        if (swingArmPanel != null) swingArmPanel.SetActive(false);
        if (wheelsPanel != null) wheelsPanel.SetActive(false);
        if (exhaustPanel != null) exhaustPanel.SetActive(false);
    }

    public void BukaMenuModifikasi()
    {
        AchievementLayout.SetActive(false);
        nonModPanel.SetActive(false);
        modPanel.SetActive(true);
        if (UpgradePanel != null) UpgradePanel.SetActive(true);
        TutupSemuaPanelUpgrade();
        TutupSemuaPanelVisual();
    }

    public void KembaliKeMenuUtama()
    {
        nonModPanel.SetActive(true);
        modPanel.SetActive(false);
        TutupSemuaPanelUpgrade();
        TutupSemuaPanelVisual();
        if (buyModPanel != null) buyModPanel.SetActive(false);
    }

    public void BukaMenuPaint() { UpgradePanel.SetActive(false); TutupSemuaPanelUpgrade(); TutupSemuaPanelVisual(); if (paintPanel != null) paintPanel.SetActive(true); }
    public void BukaMenuSwingArm() { UpgradePanel.SetActive(false); TutupSemuaPanelUpgrade(); TutupSemuaPanelVisual(); if (swingArmPanel != null) swingArmPanel.SetActive(true); }
    public void BukaMenuWheels() { UpgradePanel.SetActive(false); TutupSemuaPanelUpgrade(); TutupSemuaPanelVisual(); if (wheelsPanel != null) wheelsPanel.SetActive(true); }
    public void BukaMenuExhaust() { UpgradePanel.SetActive(false); TutupSemuaPanelUpgrade(); TutupSemuaPanelVisual(); if (exhaustPanel != null) exhaustPanel.SetActive(true); }

    public void BukaMenuUpgrade() { TutupSemuaPanelVisual(); TutupSemuaPanelUpgrade(); if (layout != null) layout.SetActive(true); if (engineUpgradeLayout != null) engineUpgradeLayout.SetActive(true); }
    public void BukaMenuUpgradeWeight() { TutupSemuaPanelVisual(); TutupSemuaPanelUpgrade(); if (layout != null) layout.SetActive(true); if (weightDownLayout != null) weightDownLayout.SetActive(true); }
    public void BukaMenuUpgradeECU() { TutupSemuaPanelVisual(); TutupSemuaPanelUpgrade(); if (layout != null) layout.SetActive(true); if (remapEccuLayout != null) remapEccuLayout.SetActive(true); }

    // Dipanggil oleh tombol "Modification"
    //public void BukaMenuModifikasi()
    //{
    //    nonModPanel.SetActive(false); // Matikan tombol-tombol utama

    //    modPanel.SetActive(true);     // Nyalakan panel/tombol modifikasi & upgrade
    //    layout.SetActive(false);
    //    UpgradePanel.SetActive(true); // Nyalakan panel upgrade (default)
    //    swingArmPanel.SetActive(false);
    //    paintPanel.SetActive(false);
    //    wheelsPanel.SetActive(false);
    //    exhaustPanel.SetActive(false);
    //}

    //public void BukaMenuUpgrade()
    //{
    //    //nonModPanel.SetActive(false); // Matikan tombol-tombol utama
    //    //modPanel.SetActive(true);     // Nyalakan panel/tombol modifikasi & upgrade
    //    layout.SetActive(true);
    //    engineUpgradeLayout.SetActive(true);
    //    weightDownLayout.SetActive(false);
    //    remapEccuLayout.SetActive(false);
    //}

    //public void BukaMenuUpgradeWeight()
    //{
    //    layout.SetActive(true);
    //    engineUpgradeLayout.SetActive(false);
    //    weightDownLayout.SetActive(true);
    //    remapEccuLayout.SetActive(false);
    //}

    //public void BukaMenuUpgradeECU()
    //{
    //    layout.SetActive(true);
    //    engineUpgradeLayout.SetActive(false);
    //    weightDownLayout.SetActive(false);
    //    remapEccuLayout.SetActive(true);
    //}

    //// Dipanggil oleh tombol "Back" (Anda perlu membuat tombol back di dalam ModBtn nantinya)
    //public void KembaliKeMenuUtama()
    //{
    //    nonModPanel.SetActive(true);
    //    modPanel.SetActive(false);
    //}

    public void UpgradeEngine()
    {
        audioSource.PlayOneShot(CoinSound);
        int lvl = DataManager.GetEngineLevel();
        if (lvl >= maxLevelUpgrade) return; // Tolak jika sudah max

        if (DataManager.SpendCoins(HitungHarga(lvl)))
        {
            DataManager.SaveEngineLevel(lvl + 1);
            UpdateUISemuaUpgrade();
        }
    }

    public void KurangiBeban()
    {
        audioSource.PlayOneShot(CoinSound);
        int lvl = DataManager.GetWeightLevel();
        if (lvl >= maxLevelUpgrade) return;

        if (DataManager.SpendCoins(HitungHarga(lvl)))
        {
            DataManager.SaveWeightLevel(lvl + 1);
            UpdateUISemuaUpgrade();
        }
    }

    public void RemapECU()
    {
        audioSource.PlayOneShot(CoinSound);
        int lvl = DataManager.GetECULevel();
        if (lvl >= maxLevelUpgrade) return;

        if (DataManager.SpendCoins(HitungHarga(lvl)))
        {
            DataManager.SaveECULevel(lvl + 1);
            UpdateUISemuaUpgrade();
        }
    }

    public void ResetUpgrade()
    {
        // Opsi untuk reset semua upgrade (jika ingin ditambahkan)
        DataManager.ResetSemuaUpgrade();
        UpdateUISemuaUpgrade();
    }

    // Fungsi utilitas untuk mematikan SEMUA panel upgrade
    //private void TutupSemuaPanelUpgrade()
    //{
    //    if (layout != null) layout.SetActive(false);
    //    if (engineUpgradeLayout != null) engineUpgradeLayout.SetActive(false);
    //    if (weightDownLayout != null) weightDownLayout.SetActive(false);
    //    if (remapEccuLayout != null) remapEccuLayout.SetActive(false);
    //}

    //// Fungsi utilitas untuk mematikan SEMUA panel modif visual
    //private void TutupSemuaPanelVisual()
    //{
    //    if (paintPanel != null) paintPanel.SetActive(false);
    //    if (swingArmPanel != null) swingArmPanel.SetActive(false);
    //    if (wheelsPanel != null) wheelsPanel.SetActive(false);
    //    if (exhaustPanel != null) exhaustPanel.SetActive(false);
    //}

    //// --- FUNGSI TOMBOL KATEGORI VISUAL ---

    //public void BukaMenuPaint()
    //{
    //    UpgradePanel.SetActive(false); // Matikan panel upgrade jika sedang aktif
    //    TutupSemuaPanelUpgrade(); // Matikan menu upgrade
    //    TutupSemuaPanelVisual();  // Reset menu visual lain
    //    if (paintPanel != null) paintPanel.SetActive(true); // Nyalakan Paint
    //}

    //public void BukaMenuSwingArm()
    //{
    //    UpgradePanel.SetActive(false);
    //    TutupSemuaPanelUpgrade();
    //    TutupSemuaPanelVisual();
    //    if (swingArmPanel != null) swingArmPanel.SetActive(true);
    //}

    //public void BukaMenuWheels()
    //{
    //    UpgradePanel.SetActive(false);
    //    TutupSemuaPanelUpgrade();
    //    TutupSemuaPanelVisual();
    //    if (wheelsPanel != null) wheelsPanel.SetActive(true);
    //}

    //public void BukaMenuExhaust()
    //{
    //    UpgradePanel.SetActive(false);
    //    TutupSemuaPanelUpgrade();
    //    TutupSemuaPanelVisual();
    //    if (exhaustPanel != null) exhaustPanel.SetActive(true);
    //}

}