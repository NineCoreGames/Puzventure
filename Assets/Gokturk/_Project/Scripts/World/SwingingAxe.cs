using UnityEngine;

namespace Puzventure.Gokturk
{
    // Swings the axe left and right like a pendulum.
    // Killing the player is not done here: the Hazard script on the same object does it.
    public class SwingingAxe : MonoBehaviour
    {
        [SerializeField] private float maxAngle = 50f; // how far it swings to each side, in degrees
        [SerializeField] private float speed = 2f;     // bigger = faster swing
        [SerializeField] private float startOffset = 0f; // so that the axes do not all swing together

        private Quaternion startRotation;

        void Start()
        {
            startRotation = transform.rotation; // remember how it was placed in the scene
        }

        void Update()
        {
            // Sin goes smoothly between -1 and 1, so the angle goes between -maxAngle and maxAngle
            float angle = Mathf.Sin(Time.time * speed + startOffset) * maxAngle;

            // turn around the forward (Z) axis, starting from the first rotation
            transform.rotation = startRotation * Quaternion.Euler(0f, 0f, angle);
        }
    }
}
