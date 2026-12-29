using UnityEngine;

namespace Puzventure.Gokturk
{
    // Turns the spiked arms around, always at the same speed.
    // Killing the player is not done here: the Hazard script on the same object does it.
    public class SpinningTrap : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 45f;

        void Update()
        {
            // a little turn every frame; deltaTime keeps the speed the same on every computer
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
        }
    }
}
