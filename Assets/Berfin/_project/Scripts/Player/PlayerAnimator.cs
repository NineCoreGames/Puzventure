using UnityEngine;

namespace Berfin
{
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private Rigidbody rb;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (animator == null || rb == null) return;

            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            animator.SetFloat("MoveSpeed", velocity.magnitude);
        }

        public void Jumped()
        {
            if (animator == null) return;
            animator.SetTrigger("Jump");
        }
    }
}