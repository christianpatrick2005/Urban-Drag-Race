using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("Referensi")]
    public GameObject cam; // Masukkan Main Camera ke sini

    [Header("Pengaturan Parallax")]
    [Range(0f, 1f)]
    [Tooltip("0 = Diam (ikut kamera), 1 = Lewat begitu saja (seperti aspal)")]
    public float parallaxEffect;

    [Header("Pengaturan Lebar (Otomatis/Manual)")]

    [Tooltip("Isi dengan Jarak X antara gambar 1 dan gambar 2")]
    public float customLength;

    //private float length;
    private float startPosX;

    void Start()
    {
        startPosX = transform.position.x;

        // Validasi agar Anda tidak lupa mengisi ukurannya
        if (customLength <= 0)
        {
            Debug.LogError("PENTING: Custom Length belum diisi di objek " + gameObject.name + "!");
        }
    }

    void Update()
    {
        // Hitung jarak pergerakan
        float temp = (cam.transform.position.x * (1 - parallaxEffect));
        float dist = (cam.transform.position.x * parallaxEffect);

        // Pindahkan posisi gambar
        transform.position = new Vector3(startPosX + dist, transform.position.y, transform.position.z);

        // KUNCI PERBAIKAN: Lompat sejauh 2 kali lipat panjang gambar
        if (temp > startPosX + customLength)
        {
            startPosX += customLength * 2f;
        }
        else if (temp < startPosX - customLength)
        {
            startPosX -= customLength * 2f;
        }
    }
}