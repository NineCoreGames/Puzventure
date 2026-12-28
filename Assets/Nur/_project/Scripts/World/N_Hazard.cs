using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

namespace Puzventure.Nur
{
    public class N_Hazard : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;

        // solid hazard (player bumps into it)
        void OnCollisionEnter(Collision collision)
        {

        }

        // trigger hazard (player passes into it)
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
        }


    }
}
