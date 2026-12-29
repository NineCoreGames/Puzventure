using UnityEngine;
using UnityEngine.InputSystem;

namespace Puzventure.Rana
{
    public class PlayerMove : MonoBehaviour
    {
        // The three knobs of movement, shown in the Inspector
        [SerializeField] private float maxSpeed = 5f;
        [SerializeField] private float acceleration = 40f;
        [SerializeField] private float turnSpeed = 720f;

        private Rigidbody rb;
        private Animator animator;
        private InputAction moveAction;
        private Vector3 direction; // where the input points
        private float grip = 1f;   // 1 = normal ground
        private Camera mainCamera;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponentInChildren<Animator>();
            moveAction = InputSystem.actions.FindAction("Move");
            mainCamera = Camera.main;
        }

        void Update()
        {
            // Every frame: read WASD, arrows or the left stick
            Vector2 input = moveAction.ReadValue<Vector2>();

            if (input.sqrMagnitude > 0.001f && mainCamera != null)
            {
                // Kameranýn ileri ve sað yönlerini al
                Vector3 forward = mainCamera.transform.forward;
                Vector3 right = mainCamera.transform.right;

                // Yüksekliði (yukarý/aþaðý eðimi) sýfýrla ki karakter yere paralel hareket etsin
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();

                // Girdiyi kameranýn baktýðý yöne dönüþtür
                direction = (forward * input.y + right * input.x).normalized;
            }
            else
            {
                direction = Vector3.zero;
            }
        }

        void FixedUpdate()
        {
            // Speed we want, speed we have (not up/down)
            Vector3 wanted = direction * maxSpeed;
            Vector3 v = rb.linearVelocity;
            Vector3 flat = new Vector3(v.x, 0f, v.z);

            // Get a little closer to the wanted speed
            float step = acceleration * grip * Time.fixedDeltaTime;
            flat = Vector3.MoveTowards(flat, wanted, step);
            rb.linearVelocity = new Vector3(flat.x, v.y, flat.z);

            // Yatay hareket hýzýný Animator'daki MoveSpeed parametresine gönder
            if (animator != null)
            {
                float currentSpeed = new Vector3(flat.x, 0f, flat.z).magnitude;
                animator.SetFloat("MoveSpeed", currentSpeed);
            }

            // Turn towards the way we are going
            if (direction == Vector3.zero) return;
            Quaternion look = Quaternion.LookRotation(direction);
            float turn = turnSpeed * Time.fixedDeltaTime;
            look = Quaternion.RotateTowards(rb.rotation, look, turn);
            rb.MoveRotation(look);
        }

        // The icy ramp calls this
        public void SetGrip(float value)
        {
            grip = value;
        }
    }
}