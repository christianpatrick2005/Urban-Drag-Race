using UnityEngine;
using UnityEngine.UI; // Untuk Image UI
using TMPro; // Untuk TextMeshPro

public class MapManager : MonoBehaviour
{
    [Header("Referensi UI Infotainment")]
    public GameObject infotainmentPanel; // Masukkan objek 'Infotalment' ke sini
    public TextMeshProUGUI mapText;      // Masukkan 'MapText' ke sini
    public Image mapImage;               // Masukkan 'MapImage' ke sini

    // Membuat struktur data khusus untuk menyimpan info map
    [System.Serializable]
    public struct DataMap
    {
        public string namaWilayah;
        public Sprite gambarWilayah;
        [Tooltip("Nama scene yang akan diload saat tombol Let's Race ditekan")]
        public string namaSceneLevel;
    }

    [Header("Database Wilayah Balap")]
    public DataMap[] daftarMap;

    // Menyimpan map mana yang sedang dipilih saat ini
    private string mapYangDipilih = "";

    void Start()
    {
        // Pastikan panel infotainment tersembunyi saat pertama kali buka map
        if (infotainmentPanel != null)
        {
            infotainmentPanel.SetActive(false);
        }
    }

    // Fungsi ini akan dipanggil oleh setiap Tombol Pin di map
    public void TampilkanInfoMap(int indexMap)
    {
        // Pastikan angka index tidak melebihi jumlah map yang ada
        if (indexMap >= 0 && indexMap < daftarMap.Length)
        {
            // 1. Ubah Teks dan Gambar sesuai data di Array
            mapText.text = daftarMap[indexMap].namaWilayah;
            mapImage.sprite = daftarMap[indexMap].gambarWilayah;

            // Simpan nama scene untuk tombol Let's Race nanti
            mapYangDipilih = daftarMap[indexMap].namaSceneLevel;

            // 2. Munculkan panel Infotainment
            infotainmentPanel.SetActive(true);
        }
    }

    // Fungsi tambahan: Jika Anda ingin membuat tombol "X" atau klik area luar untuk menutup panel
    public void TutupPanel()
    {
        infotainmentPanel.SetActive(false);
    }

    // Fungsi untuk tombol "Let's Race"
    public void MulaiBalapan()
    {
        if (!string.IsNullOrEmpty(mapYangDipilih))
        {
            // Memuat scene balapan sesuai wilayah yang dipilih
            UnityEngine.SceneManagement.SceneManager.LoadScene(mapYangDipilih);
        }
    }
}