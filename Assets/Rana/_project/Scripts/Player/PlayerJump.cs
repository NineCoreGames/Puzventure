using UnityEngine;
using UnityEngine.InputSystem;

namespace Puzventure.Rana
{
    public class PlayerJump : MonoBehaviour
    {
        [SerializeField] private float jumpForce = 4f;
        [SerializeField] private LayerMask groundLayers;

        private Rigidbody rb;
        private InputAction jumpAction;
        private RanaPlayerAnimator anim;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            jumpAction = InputSystem.actions.FindAction("Jump");
            anim = GetComponent<RanaPlayerAnimator>();
        }

        void Update()
        {
            if (!jumpAction.WasPressedThisFrame()) return;
            if (!IsGrounded()) return;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (anim != null) anim.Jumped();
        }

        bool IsGrounded()
        {
            return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
        }
    }
}