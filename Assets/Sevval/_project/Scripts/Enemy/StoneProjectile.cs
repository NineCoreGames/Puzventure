
using UnityEngine;

namespace Sevval
{
    public class StoneProjectile : MonoBehaviour
    {
        [SerializeField] private int damage = 15;
        [SerializeField] private AudioClip impactSound;

        private bool hasImpacted = false;
        private bool isLaunched = false;

        // Sadece taş fırlatıldığında aktifleşir.
        public void Launch()
        {
            isLaunched = true;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isLaunched || hasImpacted) return;

            if (collision.transform.root.CompareTag("Player"))
                return;

            BirdEnemy bird =
                collision.gameObject.GetComponentInParent<BirdEnemy>();

            // Kuşa çarpmadıysa hiçbir şey yapma.
            if (bird == null)
                return;

            hasImpacted = true;

            Vector3 hitPoint = collision.contacts.Length > 0
                ? collision.contacts[0].point
                : transform.position;

            if (impactSound != null)
                AudioSource.PlayClipAtPoint(impactSound, hitPoint);

            Debug.Log("Taş kuşa çarptı!");

            bird.TakeDamage(damage);

            // Sadece kuşa çarpan taş yok edilir.
            Destroy(gameObject);
        }
    }
}
