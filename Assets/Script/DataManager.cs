using UnityEngine;



// Gunakan 'public static class' agar tidak perlu dipasang ke objek di Unity
// dan bisa dipanggil dari script mana saja.
public static class DataManager
{
    // Kunci teks disatukan di sini agar tidak salah ketik (typo) di tempat lain
    private const string COIN_KEY = "CoinPlayer";

    // Key untuk Modifikasi
    private const string BODY_KEY = "ModBody";
    private const string KNALPOT_KEY = "ModKnalpot";
    private const string VELG_DEPAN_KEY = "ModVelgDepan";
    private const string VELG_BELAKANG_KEY = "ModVelgBelakang";
    private const string SWINGARM_KEY = "ModSwingArm";

    // Key Modifikasi Performa (BARU)
    private const string ENGINE_LVL_KEY = "LvlEngine";
    private const string WEIGHT_LVL_KEY = "LvlWeight";

    // Key Achievement
    private const string ACHIEVEMENT_1_KEY = "Achievement_Map1";
    private const string ACHIEVEMENT_2_KEY = "Achievement_AllMaps";
    private const string MAP_CLEARED_KEY = "MapCleared_";
    private const string ACHIEVEMENT_1_NOTIFIED_KEY = "Achievement1_Notified";
    private const string ACHIEVEMENT_2_NOTIFIED_KEY = "Achievement2_Notified";
    private const string ECU_LVL_KEY = "LvlECU";

    // --- GETTER (Mengambil Data Modifikasi) ---
    // Angka 0 adalah default (part standar)
    public static int GetBodyID() { return PlayerPrefs.GetInt(BODY_KEY, 0); }
    public static int GetKnalpotID() { return PlayerPrefs.GetInt(KNALPOT_KEY, 0); }
    public static int GetVelgDepanID() { return PlayerPrefs.GetInt(VELG_DEPAN_KEY, 0); }
    public static int GetVelgBelakangID() { return PlayerPrefs.GetInt(VELG_BELAKANG_KEY, 0); }
    public static int GetSwingArmID() { return PlayerPrefs.GetInt(SWINGARM_KEY, 0); }

    // --- SETTER (Menyimpan Data Modifikasi) ---
    public static void SaveBody(int id) { PlayerPrefs.SetInt(BODY_KEY, id); PlayerPrefs.Save(); }
    public static void SaveKnalpot(int id) { PlayerPrefs.SetInt(KNALPOT_KEY, id); PlayerPrefs.Save(); }
    public static void SaveVelgDepan(int id) { PlayerPrefs.SetInt(VELG_DEPAN_KEY, id); PlayerPrefs.Save(); }
    public static void SaveVelgBelakang(int id) { PlayerPrefs.SetInt(VELG_BELAKANG_KEY, id); PlayerPrefs.Save(); }
    public static void SaveSwingArm(int id) { PlayerPrefs.SetInt(SWINGARM_KEY, id); PlayerPrefs.Save(); }

    // --- GETTER & SETTER PERFORMA (BARU) ---
    public static int GetEngineLevel() { return PlayerPrefs.GetInt(ENGINE_LVL_KEY, 0); }
    public static int GetWeightLevel() { return PlayerPrefs.GetInt(WEIGHT_LVL_KEY, 0); }
    public static int GetECULevel() { return PlayerPrefs.GetInt(ECU_LVL_KEY, 0); }

    public static void SaveEngineLevel(int lvl) { PlayerPrefs.SetInt(ENGINE_LVL_KEY, lvl); PlayerPrefs.Save(); }
    public static void SaveWeightLevel(int lvl) { PlayerPrefs.SetInt(WEIGHT_LVL_KEY, lvl); PlayerPrefs.Save(); }
    public static void SaveECULevel(int lvl) { PlayerPrefs.SetInt(ECU_LVL_KEY, lvl); PlayerPrefs.Save(); }

    // Mengecek apakah pemain sudah membeli part tersebut (ID 0 / Original selalu dianggap sudah punya)
    public static bool CekKepemilikanMod(string kategoriKey, int idBarang)
    {
        if (idBarang == 0) return true; // Barang bawaan pabrik gratis

        // Membaca dari PlayerPrefs. Nilai 1 berarti punya, 0 berarti belum.
        return PlayerPrefs.GetInt(kategoriKey + "_Owned_" + idBarang, 0) == 1;
    }

    // Membuka kunci part setelah dibeli
    public static void BukaKunciMod(string kategoriKey, int idBarang)
    {
        PlayerPrefs.SetInt(kategoriKey + "_Owned_" + idBarang, 1);
        PlayerPrefs.Save();
    }

    // Fungsi untuk MENGAMBIL total koin
    public static int GetTotalCoins()
    {
        return PlayerPrefs.GetInt(COIN_KEY, 500);
    }

    // Fungsi untuk MENAMBAH koin
    public static void AddCoins(int amount)
    {
        int currentCoins = GetTotalCoins();
        PlayerPrefs.SetInt(COIN_KEY, currentCoins + amount);
        PlayerPrefs.Save();
    }

    // Fungsi untuk MENGURANGI koin (berguna nanti untuk fitur Beli Upgrade/Motor)
    public static bool SpendCoins(int amount)
    {
        int currentCoins = GetTotalCoins();

        // Cek apakah uangnya cukup
        if (currentCoins >= amount)
        {
            PlayerPrefs.SetInt(COIN_KEY, currentCoins - amount);
            PlayerPrefs.Save();
            return true; // Transaksi berhasil
        }
        else
        {
            return false; // Transaksi gagal (uang tidak cukup)
        }
    }

    // Mengembalikan semua level upgrade ke 0
    public static void ResetSemuaUpgrade()
    {
        PlayerPrefs.SetInt(ENGINE_LVL_KEY, 0);
        PlayerPrefs.SetInt(WEIGHT_LVL_KEY, 0);
        PlayerPrefs.SetInt(ECU_LVL_KEY, 0);
        PlayerPrefs.Save();
    }

    // --- ACHIEVEMENT SYSTEM ---

    // Menandai sebuah map sebagai sudah diselesaikan (dipanggil saat player menang)
    public static void TandaiMapSelesai(string namaSceneMap)
    {
        PlayerPrefs.SetInt(MAP_CLEARED_KEY + namaSceneMap, 1);
        PlayerPrefs.Save();
    }

    // Mengecek apakah sebuah map sudah diselesaikan
    public static bool ApakahMapSudahSelesai(string namaSceneMap)
    {
        return PlayerPrefs.GetInt(MAP_CLEARED_KEY + namaSceneMap, 0) == 1;
    }

    // Mengecek dan membuka Achievement 1 (Selesaikan Map Pertama)
    public static void CekDanBukaAchievement1()
    {
        // Buka jika salah satu map mana saja sudah selesai
        if (ApakahMapSudahSelesai("Game1") || 
            ApakahMapSudahSelesai("Game2") || 
            ApakahMapSudahSelesai("Game3") || 
            ApakahMapSudahSelesai("Game4"))
        {
            PlayerPrefs.SetInt(ACHIEVEMENT_1_KEY, 1);
            PlayerPrefs.Save();
        }
    }

    // Mengecek dan membuka Achievement 2 (Selesaikan Semua Map)
    public static void CekDanBukaAchievement2()
    {
        // Cek apakah semua 4 map sudah diselesaikan
        if (ApakahMapSudahSelesai("Game1") &&
            ApakahMapSudahSelesai("Game2") &&
            ApakahMapSudahSelesai("Game3") &&
            ApakahMapSudahSelesai("Game4"))
        {
            PlayerPrefs.SetInt(ACHIEVEMENT_2_KEY, 1);
            PlayerPrefs.Save();
        }
    }

    // Getter status achievement
    public static bool GetAchievement1Unlocked()
    {
        return PlayerPrefs.GetInt(ACHIEVEMENT_1_KEY, 0) == 1;
    }

    public static bool GetAchievement2Unlocked()
    {
        return PlayerPrefs.GetInt(ACHIEVEMENT_2_KEY, 0) == 1;
    }

    // --- NOTIFIKASI ACHIEVEMENT ---

    // Mengecek apakah notifikasi achievement 1 sudah pernah ditampilkan
    public static bool ApakahAchievement1SudahDinotif()
    {
        return PlayerPrefs.GetInt(ACHIEVEMENT_1_NOTIFIED_KEY, 0) == 1;
    }

    // Mengecek apakah notifikasi achievement 2 sudah pernah ditampilkan
    public static bool ApakahAchievement2SudahDinotif()
    {
        return PlayerPrefs.GetInt(ACHIEVEMENT_2_NOTIFIED_KEY, 0) == 1;
    }

    // Menandai notifikasi achievement 1 sudah ditampilkan
    public static void TandaiAchievement1Dinotif()
    {
        PlayerPrefs.SetInt(ACHIEVEMENT_1_NOTIFIED_KEY, 1);
        PlayerPrefs.Save();
    }

    // Menandai notifikasi achievement 2 sudah ditampilkan
    public static void TandaiAchievement2Dinotif()
    {
        PlayerPrefs.SetInt(ACHIEVEMENT_2_NOTIFIED_KEY, 1);
        PlayerPrefs.Save();
    }

    // (Opsional) Mengembalikan uang dan semua modifikasi ke awal
    public static void HardResetSaveData()
    {
        PlayerPrefs.DeleteAll(); // Menghapus SEMUA data PlayerPrefs yang tersimpan
        PlayerPrefs.Save();
        Debug.Log("Semua data save telah dihapus!");
    }

}