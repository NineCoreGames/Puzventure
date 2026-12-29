using UnityEngine;
using TMPro;

public class N_WaveSpawner : MonoBehaviour
{
    [SerializeField] private N_Enemy enemyPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private N_Wave[] waves;

    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    private AudioSource speaker;
    private float clock;
    private int next;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        waveText.text = "";
    }

    void Update()
    {
        clock += Time.deltaTime;

        if (next >= waves.Length) return;
        if (clock < waves[next].startTime) return;

        SpawnWave(waves[next]);
        next++;

        waveText.text = "Wave " + next + "/" + waves.Length;
        speaker.PlayOneShot(warnSound);
    }

    void SpawnWave(N_Wave wave)
    {
        for (int i = 0; i < wave.count; i++)
        {
            Transform gate = gates[i % gates.Length];

            N_Enemy enemy = Instantiate(
                enemyPrefab, gate.position, gate.rotation);

            enemy.Setup(patrolPoints, wave.speed);
        }
    }
}