using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ditambahkan untuk mengontrol perpindahan scene

public class SceneController : MonoBehaviour
{
    [Header("Pengaturan Scene Menu")]
    [Tooltip("Ketik persis nama file Scene menu utama Anda di sini")]
    public string namaSceneMenu = "MainMenu";

    // Fungsi ini akan dipanggil oleh tombol Restart
    public void RestartGame()
    {
        // Membaca scene apa yang sedang aktif sekarang, lalu memuatnya kembali dari awal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Fungsi ini akan dipanggil oleh tombol Menu
    public void GoToMainMenu()
    {
        // Memuat scene menu utama berdasarkan nama yang diisi di Inspector
        SceneManager.LoadScene(namaSceneMenu);
    }

    public void PlayGame()
    {
        // Asumsikan scene bal
        SceneManager.LoadScene("Game1");
    }

    public void MapSelect()
    {
        // Memuat scene pemilihan map
        SceneManager.LoadScene("Maps");
    }

    public void Exit()
    {
        // Keluar dari aplikasi
        Application.Quit();
    }

    public void Back()
    {
        // Kembali ke scene sebelumnya
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

}