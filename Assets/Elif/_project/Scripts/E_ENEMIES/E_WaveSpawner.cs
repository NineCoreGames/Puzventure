using UnityEngine;
using TMPro;

public class E_WaveSpawner : MonoBehaviour
{
    // neyi kopyalasın, kopyalar nerede çıksın, nerede devriye gezsin
    [SerializeField] private E_Enemy enemyPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints;
    // zorluk eğrisi: her dalga bir satır
    [SerializeField] private E_Wave[] waves;
    // uyarı: HUD'da bir satır ve bir ses
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    private AudioSource speaker;
    private float clock;  // tur başladığından beri geçen saniye
    private int next;     // sıradaki dalga: 0 = ilki

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        waveText.text = "";  // henüz dalga yok
    }

    void Update()
    {
        clock += Time.deltaTime;
        if (next >= waves.Length) return;            // tüm dalgalar çıktı
        if (clock < waves[next].startTime) return;   // henüz zamanı değil

        SpawnWave(waves[next]);
        next++;

        // oyuncuya söyle: kaçıncı dalga, toplam kaç
        waveText.text = "Wave " + next + "/" + waves.Length;
        speaker.PlayOneShot(warnSound);
    }

    // count kadar düşman, her biri sıradaki kapıdan
    void SpawnWave(E_Wave wave)
    {
        for (int i = 0; i < wave.count; i++)
        {
            // kapı 0, 1, 2, 0, 1, 2 … sırayla
            Transform gate = gates[i % gates.Length];
            E_Enemy enemy = Instantiate(enemyPrefab, gate.position, gate.rotation);
            enemy.Setup(patrolPoints, wave.speed);
        }
    }
}