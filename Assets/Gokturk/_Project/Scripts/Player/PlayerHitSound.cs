using UnityEngine;

namespace Puzventure.Gokturk
{
    [RequireComponent(typeof(AudioSource))]
    public class PlayerHitSound : MonoBehaviour
    {
        [SerializeField] private AudioClip hitSound;
        // stops the sound spamming if you touch several hazards at once
        [SerializeField] private float hitCooldown = 0.3f;

        private AudioSource audioSource;
        private float nextHitTime;

        void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        // hazards with Is Trigger ticked
        void OnTriggerEnter(Collider other)
        {
            TryPlayHit(other.gameObject);
        }

        // solid hazards
        void OnCollisionEnter(Collision collision)
        {
            TryPlayHit(collision.collider.gameObject);
        }

        void TryPlayHit(GameObject other)
        {
            if (!other.CompareTag("Hazard")) return;
            if (Time.time < nextHitTime) return;

            audioSource.PlayOneShot(hitSound);
            nextHitTime = Time.time + hitCooldown;
        }
    }
}