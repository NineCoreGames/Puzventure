
using UnityEngine;
using Unity.Cinemachine;

namespace Sevval
{
    public class Hazard : MonoBehaviour
    {
        public enum HazardType
        {
            Spider,
            Water
        }

        [Header("Hazard Settings")]
        public HazardType hazardType;

        [Header("Game Over")]
        [SerializeField] private GameOver gameOver;

        private CinemachineImpulseSource shake;

        void Start()
        {
            shake = GetComponent<CinemachineImpulseSource>();
        }

        void OnTriggerEnter(Collider other)
        {
            PlayerCarry carry = other.GetComponent<PlayerCarry>();

            if (carry == null) return;

            if (hazardType == HazardType.Spider)
            {
                if (!carry.IsCarrying()) return;

                carry.DropCargo();

                Debug.Log(name + " knocked the cargo off!");

                if (shake != null)
                    shake.GenerateImpulse();
            }

            else if (hazardType == HazardType.Water)
            {
                if (gameOver != null)
                {
                    gameOver.Show();
                }
                else
                {
                    Debug.LogError("GameOver referansı atanmamış!");
                }
            }
        }
    }
}
