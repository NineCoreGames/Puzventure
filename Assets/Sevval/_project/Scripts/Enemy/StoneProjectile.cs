
using UnityEngine;

namespace Sevval
{
    public class StoneProjectile : MonoBehaviour
    {
        [SerializeField] private int damage = 15;
        [SerializeField] private AudioClip impactSound;

        private bool hasImpacted = false;

        private void OnCollisionEnter(Collision collision)
        {
            if (hasImpacted) return;

            hasImpacted = true;

            // Çarpışma noktasını bul
            Vector3 hitPoint = collision.contacts.Length > 0
                ? collision.contacts[0].point
                : transform.position;

            // Çarpma sesini çal
            if (impactSound != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, hitPoint);
            }

            // Kuşu bul
            BirdEnemy bird =
                collision.gameObject.GetComponentInParent<BirdEnemy>();

            if (bird != null)
            {
                bird.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
