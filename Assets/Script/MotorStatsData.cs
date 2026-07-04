using UnityEngine;

[CreateAssetMenu(fileName = "NewMotorStats", menuName = "DragRace/Motor Stats")]
public class MotorStatsData : ScriptableObject
{
    [Header("Status Bawaan Pabrik (Patokan Awal)")]
    public float baseHorsepower = 8f;
    public float baseMaxTorque = 8f;
    public float baseWeight = 93f;
    public float baseMaxRPM = 7000f;

    [Header("Status Saat Ini (Hasil Kalkulasi UI)")]
    // Variabel ini yang dibaca oleh UI dan balapan
    public float horsepower;
    public float maxTorque;
    public float weight;
    public float maxRPM;

    public void HitungUlangStatus(int engineLvl, int weightLvl, int ecuLvl)
    {
        // PERBAIKAN: Hitungan sekarang selalu ditambah dari "base" (status pabrik)
        // Bukan lagi menambah dari dirinya sendiri yang sudah besar
        horsepower = baseHorsepower + (engineLvl * 3f);
        maxTorque = baseMaxTorque + (engineLvl * 2f);
        weight = baseWeight - (weightLvl * 2f);
        maxRPM = baseMaxRPM + (ecuLvl * 1000f);
    }
}