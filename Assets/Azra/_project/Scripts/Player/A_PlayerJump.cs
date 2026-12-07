using UnityEngine;
using UnityEngine.InputSystem;

public class A_PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 4f;
    // Hangi layer'lar "zemin" sayilsin? Inspector'dan "Ground" secilecek
    [SerializeField] private LayerMask groundLayers;

    private Rigidbody rb;
    private InputAction jumpAction;
    private A_PlayerAnimator anim;    // YENI (W09): ziplamayi gosteren script

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        anim = GetComponent<A_PlayerAnimator>();   // YENI: ayni objede ara, yoksa null
    }

    void Update()
    {
        // Space / gamepad A - sadece basildigi karede
        if (!jumpAction.WasPressedThisFrame()) return;
        // Havadaysa ziplama
        if (!IsGrounded()) return;

        // Tek bir yukari itis (Impulse = anlik kuvvet)
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        // YENI: govde de gostersin
        if (anim != null) anim.Jumped();
    }

    // Ayagimizin altinda Ground var mi?
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
    }
}