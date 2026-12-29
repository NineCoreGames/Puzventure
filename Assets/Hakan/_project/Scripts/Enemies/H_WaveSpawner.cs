using UnityEngine;
using TMPro;

public class H_WaveSpawner : MonoBehaviour
{
    [SerializeField] private H_Enemy enemyPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private H_Wave[] waves;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private AudioClip warnSound;

    private AudioSource speaker;
    private float clock;
    private int next;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        if (waveText != null) waveText.text = "";
    }

    void Update()
    {
        clock += Time.deltaTime;
        if (next >= waves.Length) return;
        if (clock < waves[next].startTime) return;

        SpawnWave(waves[next]);
        next++;

        if (waveText != null)
            waveText.text = "Wave " + next + "/" + waves.Length;
        if (speaker != null && warnSound != null)
            speaker.PlayOneShot(warnSound);
    }

    void SpawnWave(H_Wave wave)
    {
        for (int i = 0; i < wave.count; i++)
        {
            Transform gate = gates[i % gates.Length];
            H_Enemy enemy = Instantiate(enemyPrefab, gate.position, gate.rotation);
            enemy.Setup(patrolPoints, wave.speed);
        }
    }
}