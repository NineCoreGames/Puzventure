using UnityEngine;

namespace Puzventure.Rana
{
    public class AltarZone : MonoBehaviour
    {
        // Skoru artýk Round objesi tutuyor
        [SerializeField] private Round round;

        // Yeni: teslimat sesi, parçacýk patlamasý ve yükselen "+3" pop-up'ý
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
            ExplorerCarry carry = other.GetComponent<ExplorerCarry>();
            if (carry == null) return;
            if (!carry.IsCarrying()) return;

            // Rünü teslim al ve puanýný Round'a ekle
            RuneStone rune = carry.HandOver();
            if (rune != null)
            {
                int points = rune.Points();
                if (round != null)
                {
                    round.AddPoints(points);
                }

                // Rünün bulunduðu noktada ses, parçacýk ve pop-up üret
                Vector3 spot = rune.transform.position;
                if (speaker != null && deliverSound != null)
                {
                    speaker.PlayOneShot(deliverSound);
                }
                if (burstPrefab != null)
                {
                    Instantiate(burstPrefab, spot, Quaternion.identity);
                }
                if (popupPrefab != null)
                {
                    Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
                    popup.Show("+" + points);
                }

                // Konumunu aldýktan sonra rünü yok et
                Destroy(rune.gameObject);
            }
        }
    }
}