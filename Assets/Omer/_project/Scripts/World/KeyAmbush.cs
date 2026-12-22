using System.Collections;
using UnityEngine;

public class KeyAmbush : MonoBehaviour
{
    [SerializeField] private PlayerStatus player;
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform gate;            // anahtarın yerindeki gate
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float delay = 2f;          // anahtardan kaç sn sonra
    [SerializeField] private float speed = 4f;
    [SerializeField] private AudioClip warnSound;

    private bool hadKey;
    private Enemy current;
    private AudioSource speaker;

    void Start() { speaker = GetComponent<AudioSource>(); }

    void Update()
    {
        bool hasKey = player.HasKey();

        if (hasKey && !hadKey) StartCoroutine(SpawnAfterDelay());   // anahtar alındı
        if (!hasKey && hadKey && current != null)                   // kaybedildi / teslim edildi
        {
            Destroy(current.gameObject);
            current = null;
        }
        hadKey = hasKey;
    }

    IEnumerator SpawnAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        if (!player.HasKey() || current != null) yield break;   // bu arada anahtar gittiyse doğma

        current = Instantiate(enemyPrefab, gate.position, gate.rotation);
        current.Setup(patrolPoints, speed);
        current.StartChase();
        if (speaker != null && warnSound != null) speaker.PlayOneShot(warnSound);
    }
}