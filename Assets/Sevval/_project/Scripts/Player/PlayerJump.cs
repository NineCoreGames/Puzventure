
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sevval
{
    public class PlayerJump : MonoBehaviour
    {
        [Header("Jump")]
        [SerializeField] private float jumpForce = 5f;

        [Header("Ground Check")]
        [SerializeField] private LayerMask groundLayers;

        private Rigidbody rb;
        private InputAction jumpAction;
        private PlayerInventory inventory;
        private Collider playerCollider;

        void Start()
        {
            playerCollider = GetComponent<Collider>();
            rb = GetComponent<Rigidbody>();
            inventory = GetComponent<PlayerInventory>();

            jumpAction = InputSystem.actions.FindAction("Jump");

            if (jumpAction == null)
            {
                Debug.LogError("Jump action bulunamadı!");
            }
        }

        void Update()
        {
            if (jumpAction == null) return;

            if (!jumpAction.WasPressedThisFrame()) return;

            Debug.Log("SPACE ALGILANDI");

            if (!IsGrounded())
            {
                Debug.Log("KARAKTER YERDE ALGILANMIYOR");
                return;
            }

            Debug.Log("YERDE ALGILANDI - ZIPLAMA BAŞLIYOR");
            Debug.Log("Rigidbody Mass: " + rb.mass);

            float weightMultiplier = 1f;

            if (inventory != null)
            {
                weightMultiplier = Mathf.Clamp(
                    1f - (inventory.TotalStoneWeight * 0.1f),
                    0.4f,
                    1f
                );
            }

            rb.AddForce(
                Vector3.up * jumpForce * weightMultiplier,
                ForceMode.Impulse
            );
        }

        bool IsGrounded()
        {
            if (playerCollider == null) return false;

            Bounds bounds = playerCollider.bounds;

            Vector3 origin = new Vector3(
                bounds.center.x,
                bounds.min.y + 0.05f,
                bounds.center.z
            );

            Debug.DrawRay(origin, Vector3.down * 0.5f, Color.green);

            return Physics.Raycast(
                origin,
                Vector3.down,
                0.5f,
                groundLayers,
                QueryTriggerInteraction.Ignore
            );
        }
    }
}
