using UnityEngine;

namespace Puzventure.Omer
{
    // Only moves the platform. Carrying the player is PlayerMove's job:
    // it measures the ground's speed and adds it to the player's own.
    // Do not parent the player to the platform: moving the parent of an
    // interpolated Rigidbody overwrites its position and slows it down.
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private float distance = 3f;
        [SerializeField] private float speed = 2f;
        [SerializeField] private Vector3 moveDirection = Vector3.right; 

        private Vector3 startPosition;
        private Rigidbody rb;

        private void Awake()
        {
            // kinematic: moved by this script, not by gravity or pushes
            if (!TryGetComponent(out rb)) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            startPosition = transform.position;
            moveDirection = moveDirection.normalized; 
        }

        private void FixedUpdate()
        {
            // physics steps, so the speed does not depend on the frame rate
            float offset = Mathf.Sin(Time.fixedTime * speed) * distance;
            rb.MovePosition(startPosition + (moveDirection * offset));
        }
    }
}
