using UnityEngine;
using UnityEngine.InputSystem;

public class A_PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 4f;
    // Hangi layer'lar "zemin" sayilsin? Inspector'dan "Ground" secilecek
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private AudioClip jumpSound;   // YENI (W10): ziplama sesi

    private Rigidbody rb;
    private InputAction jumpAction;
    private A_PlayerAnimator anim;    // ziplamayi gosteren script (W09)
    private AudioSource voice;        // YENI (W10): oyuncunun hoparloru

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        anim = GetComponent<A_PlayerAnimator>();   // yoksa null
        voice = GetComponent<AudioSource>();       // YENI (W10)
    }

    void Update()
    {
        // Space / gamepad A - sadece basildigi karede
        if (!jumpAction.WasPressedThisFrame()) return;
        // Havadaysa ziplama
        if (!IsGrounded()) return;

        // Tek bir yukari itis (Impulse = anlik kuvvet)
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        // govde de gostersin (W09)
        if (anim != null) anim.Jumped();
        // YENI (W10): ve duyulsun
        if (voice != null && jumpSound != null) voice.PlayOneShot(jumpSound);
    }

    // Ayagimizin altinda Ground var mi?
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
    }
}