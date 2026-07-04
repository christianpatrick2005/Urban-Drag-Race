using UnityEngine;

public class RoadPropManager : MonoBehaviour
{
    [Header("Referensi")]
    public Transform cameraTransform; // Masukkan Main Camera
    public GameObject[] propPrefabs;  // Masukkan prefab lampu, rambu, tempat sampah

    [Header("Pengaturan Pool")]
    public int poolSize = 10;         // Jumlah maksimal objek yang ada di lintasan
    public float distanceBetweenProps = 15f; // Jarak antar tiang/rambu
    public float spawnXStart = 20f;   // Jarak objek pertama dari kamera
    public float despawnDistance = -15f; // Jarak di belakang kamera sebelum objek dipindah

    private GameObject[] propPool;

    void Start()
    {
        if (cameraTransform == null) cameraTransform = Camera.main.transform;

        propPool = new GameObject[poolSize];
        float currentX = cameraTransform.position.x + spawnXStart;

        // Generate objek pertama kali
        for (int i = 0; i < poolSize; i++)
        {
            // Pilih prefab secara acak dari array
            GameObject randomPrefab = propPrefabs[Random.Range(0, propPrefabs.Length)];

            // Buat objek di scene
            // PERBAIKAN Y: Gunakan randomPrefab.transform.position.y agar tingginya sesuai dengan desain awal prefab
            propPool[i] = Instantiate(randomPrefab, new Vector3(currentX, randomPrefab.transform.position.y, 0), Quaternion.identity, transform);

            // Tambahkan jarak untuk objek berikutnya
            currentX += distanceBetweenProps;
        }
    }

    void Update()
    {
        // Cek posisi setiap objek setiap frame
        for (int i = 0; i < poolSize; i++)
        {
            GameObject prop = propPool[i];

            // Jika objek sudah jauh di belakang kamera
            if (prop.transform.position.x < cameraTransform.position.x + despawnDistance)
            {
                // Cari posisi objek yang paling depan saat ini
                float furthestX = GetFurthestPropX();

                // Pindahkan objek yang di belakang ini ke posisi paling depan
                // PERBAIKAN Y: Gunakan prop.transform.position.y (posisi Y saat ini dari objek tersebut)
                prop.transform.position = new Vector3(furthestX + distanceBetweenProps, prop.transform.position.y, 0);
            }
        }
    }

    // Fungsi untuk mencari objek mana yang posisinya paling jauh di depan
    float GetFurthestPropX()
    {
        float maxX = float.MinValue;
        for (int i = 0; i < poolSize; i++)
        {
            if (propPool[i].transform.position.x > maxX)
            {
                maxX = propPool[i].transform.position.x;
            }
        }
        return maxX;
    }
}