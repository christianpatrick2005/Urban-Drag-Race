using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    // Menyimpan wujud BGMManager ini agar bisa dicek dari scene manapun
    private static BGMManager instance;
    private AudioSource audioSource;
    [Header("Pengaturan BGM")]
    [Tooltip("Ketik nama scene di mana musik harus MATI (misal: Game1, Race_Kenjeran)")]
    public string[] daftarSceneTanpaBGM;

    void Awake()
    {
        // Mengecek apakah di dalam game sudah ada BGMManager yang menyala
        if (instance == null)
        {
            // Jika belum ada, jadikan objek ini sebagai BGM utamanya
            instance = this;
            
            // Perintah ini yang membuat objek TIDAK HANCUR saat pindah scene
            DontDestroyOnLoad(gameObject);

            // Ambil komponen AudioSource yang menempel di objek ini
            audioSource = GetComponent<AudioSource>();

            // Daftarkan fungsi OnSceneLoaded agar dipanggil otomatis setiap kali pindah scene
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            // Jika pemain kembali ke Main Menu dan BGM sudah ada yang menyala dari sebelumnya,
            // hancurkan BGM yang baru ini agar suaranya tidak dobel/tumpang tindih.
            Destroy(gameObject);
        }
    }

    // Fungsi ini akan otomatis dipanggil setiap kali scene berubah
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // mengecek apakah ada scene yang tidak boleh pakai bgm
        bool apakahSceneAdaDiDaftarHitam = false;
        foreach (string namaScene in daftarSceneTanpaBGM)
        {
            if (scene.name == namaScene)
            {
                apakahSceneAdaDiDaftarHitam = true;
                break;
            }
        }

        if (apakahSceneAdaDiDaftarHitam)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.UnPause();
        }
    }

    // Mencegah error memori jika objek ini dihancurkan saat keluar dari game
    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
