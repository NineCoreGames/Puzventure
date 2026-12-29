
using UnityEngine;

namespace Sevval
{
    public class DeliveryZone : MonoBehaviour
    {
        private int score; // points delivered so far

        [Header("Delivery Effects")]
        [SerializeField] private AudioClip deliverSound;
        [SerializeField] private ParticleSystem burstPrefab;
        [SerializeField] private Popup popupPrefab;

        private AudioSource speaker;

        void Start()
        {
            speaker = GetComponent<AudioSource>();
        }

        void OnTriggerEnter(Collider other)
        {
            // Who? the courier, carrying cargo
            PlayerCarry carry = other.GetComponent<PlayerCarry>();

            if (carry == null) return;
            if (!carry.IsCarrying()) return;

            // Take the cargo
            Cargo cargo = carry.HandOver();

            // Calculate score
            int points = cargo.Points();
            score += points;

            Debug.Log("Delivered! +" + points + " Score: " + score);

            // Get cargo position
            Vector3 spot = cargo.transform.position;

            // Play delivery sound
            if (speaker != null && deliverSound != null)
            {
                speaker.PlayOneShot(deliverSound);
            }

            // Spawn particle effect
            if (burstPrefab != null)
            {
                Instantiate(burstPrefab, spot, Quaternion.identity);
            }

            // Show score popup
            if (popupPrefab != null)
            {
                Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
                popup.Show("+" + points);
            }

            // Destroy delivered cargo
            Destroy(cargo.gameObject);
        }
    }
}
