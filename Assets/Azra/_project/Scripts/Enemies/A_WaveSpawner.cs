using UnityEngine;
using TMPro;

public class A_WaveSpawner : MonoBehaviour
{
    // neyi kopyalayacak, kopyalar nerede cikacak, nerede devriye gezecekler
    [SerializeField] private A_Enemy enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform[] patrolPoints;
    // zorluk egrisi: her dalga icin bir satir
    [SerializeField] private A_Wave[] waves;
    // uyari: HUD'da bir satir ve bir ses
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    private AudioSource speaker;
    private float clock;       // tur basladigindan beri gecen saniye
    private int next;          // gonderilecek siradaki dalga: 0 = ilki
    private int nextSpawn;     // YENI: siradaki spawn noktasi - dalgalar boyunca doner

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        waveText.text = "";   // henuz dalga yok
    }

    void Update()
    {
        clock += Time.deltaTime;
        if (next >= waves.Length) return;                // butun dalgalar gonderildi
        if (clock < waves[next].startTime) return;       // henuz vakti gelmedi

        SpawnWave(waves[next]);
        next++;
        // oyuncuya soyle: kacinci dalga, kac dalgadan
        waveText.text = "Wave " + next + "/" + waves.Length;
        speaker.PlayOneShot(warnSound);
    }

    // count kadar dusman, her biri siradaki spawn noktasinda
    void SpawnWave(A_Wave wave)
    {
        for (int i = 0; i < wave.count; i++)
        {
            // YENI: dalga her seferinde 0'dan baslamiyor, kaldigi yerden devam ediyor
            Transform spawn = spawnPoints[nextSpawn % spawnPoints.Length];
            nextSpawn++;
            A_Enemy enemy = Instantiate(enemyPrefab, spawn.position, spawn.rotation);
            enemy.Setup(patrolPoints, wave.speed);
        }
    }
}