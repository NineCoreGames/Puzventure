using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

namespace Puzventure.Gokturk
{
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;

        // solid hazard (player bumps into it)
        void OnCollisionEnter(Collision collision)
        {
            TryRestart(collision.collider);
        }

        // trigger hazard (player passes into it)
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
        }

        private void TryRestart(Collider other)
        {
            // only react to the player, not other objects
            if (other.GetComponentInParent<PlayerMove>() == null) return;

            // reload the scene we are in right now
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
