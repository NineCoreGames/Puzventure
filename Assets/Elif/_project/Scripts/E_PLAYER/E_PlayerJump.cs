using UnityEngine;
using UnityEngine.InputSystem;

public class E_PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private AudioClip jumpSound;  // yeni

    private Rigidbody rb;
    private InputAction jumpAction;
    private E_PlayerAnimator anim;
    private AudioSource voice;  // yeni: oyuncunun hoparlörü

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        anim = GetComponent<E_PlayerAnimator>();
        voice = GetComponent<AudioSource>();  // yeni
    }

    void Update()
    {
        if (!jumpAction.WasPressedThisFrame()) return;
        if (!IsGrounded()) return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        if (anim != null) anim.Jumped();
        voice.PlayOneShot(jumpSound);  // yeni: zıplama sesi
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
    }
}