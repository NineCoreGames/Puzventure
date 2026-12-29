using System.Collections;
using UnityEngine;

namespace Berfin
{
    public class WaveSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform[] spawnGates;
        [SerializeField] private Transform[] patrolPoints;

        [Header("Wave Settings")]
        [SerializeField] private int startingCount = 2;
        [SerializeField] private int countIncrement = 1;
        [SerializeField] private float spawnInterval = 1.5f;
        [SerializeField] private float timeBetweenWaves = 12f;
        [SerializeField] private float baseSpeed = 3f;
        [SerializeField] private float speedIncrement = 0.5f;
        [SerializeField] private bool autoStart = true;

        private int currentWave;
        private bool isSpawning;
        private Coroutine waveLoopRoutine;

        public int CurrentWave => currentWave;

        private void Start()
        {
            if (autoStart)
            {
                StartWaves();
            }
        }

        public void StartWaves()
        {
            if (waveLoopRoutine != null) return;
            waveLoopRoutine = StartCoroutine(WaveLoop());
        }

        public void StopWaves()
        {
            if (waveLoopRoutine == null) return;
            StopCoroutine(waveLoopRoutine);
            waveLoopRoutine = null;
            isSpawning = false;
        }

        [SerializeField] private int maxWaves = 3; // 0 yaparsan sınırsız

        private IEnumerator WaveLoop()
        {
            while (maxWaves <= 0 || currentWave < maxWaves)
            {
                currentWave++;
                int count = startingCount + (currentWave - 1) * countIncrement;
                float speed = baseSpeed + (currentWave - 1) * speedIncrement;

                yield return StartCoroutine(SpawnWave(count, speed));
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }


        private IEnumerator SpawnWave(int count, float speed)
        {
            if (enemyPrefab == null || spawnGates == null || spawnGates.Length == 0)
            {
                Debug.LogWarning("[Rune Vault] WaveSpawner eksik referans nedeniyle dalga başlatamadı.");
                yield break;
            }

            isSpawning = true;

            for (int i = 0; i < count; i++)
            {
                Transform gate = spawnGates[Random.Range(0, spawnGates.Length)];
                if (gate != null)
                {
                    Enemy enemy = Instantiate(enemyPrefab, gate.position, gate.rotation);
                    enemy.Setup(patrolPoints, speed);
                }

                if (spawnInterval > 0f)
                {
                    yield return new WaitForSeconds(spawnInterval);
                }
            }

            isSpawning = false;
        }
    }
}
