using System.Collections;
using UnityEngine;

namespace Puzventure.Rana
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform[] gates;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private Wave[] waves;
        [SerializeField] private float timeBetweenWaves = 5f;

        private void Start()
        {
            StartCoroutine(RunWaves());
        }

        private IEnumerator RunWaves()
        {
            if (enemyPrefab == null || gates == null || gates.Length == 0 || waves == null)
                yield break;

            for (int w = 0; w < waves.Length; w++)
            {
                Wave wave = waves[w];

                for (int i = 0; i < wave.enemyCount; i++)
                {
                    Transform gate = gates[Random.Range(0, gates.Length)];
                    if (gate != null)
                    {
                        Enemy spawned = Instantiate(enemyPrefab, gate.position, gate.rotation);
                        spawned.Setup(patrolPoints, wave.enemySpeed);
                    }

                    if (wave.spawnInterval > 0f)
                        yield return new WaitForSeconds(wave.spawnInterval);
                }

                if (w < waves.Length - 1 && timeBetweenWaves > 0f)
                    yield return new WaitForSeconds(timeBetweenWaves);
            }
        }
    }
}