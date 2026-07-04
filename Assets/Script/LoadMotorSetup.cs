using UnityEngine;

public class LoadMotorSetup : MonoBehaviour
{
    public SpriteRenderer bodyRenderer, knalpotRenderer, velgDepanRenderer, velgBelakangRenderer, swingArmRenderer;

    [Header("Database Gambar")]
    public Sprite[] daftarBody;
    public Sprite[] daftarKnalpot;
    public Sprite[] daftarVelgDepan;
    public Sprite[] daftarVelgBelakang;
    public Sprite[] daftarSwingArm;

    void Start()
    {
        bodyRenderer.sprite = daftarBody[DataManager.GetBodyID()];
        knalpotRenderer.sprite = daftarKnalpot[DataManager.GetKnalpotID()];
        swingArmRenderer.sprite = daftarSwingArm[DataManager.GetSwingArmID()];

        // Menerapkan gambar velg depan dan belakang secara terpisah
        velgDepanRenderer.sprite = daftarVelgDepan[DataManager.GetVelgDepanID()];
        velgBelakangRenderer.sprite = daftarVelgBelakang[DataManager.GetVelgBelakangID()];
    }
}