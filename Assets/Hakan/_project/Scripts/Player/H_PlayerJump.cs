using UnityEngine;
using UnityEngine.InputSystem;

public class H_PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 4f;
    [SerializeField] private LayerMask groundLayers;
    
    private Rigidbody rb;
    private InputAction jumpAction;
    
    // YENÝ: Vücuda zýpladýðýný haber verecek olan animatör kodumuz[cite: 89, 90]
    private H_PlayerAnimator anim; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        
        // YENÝ: Karakterdeki Animator scriptimizi bul[cite: 89, 90]
        anim = GetComponent<H_PlayerAnimator>(); 
    }

    void Update()
    {
        if (!jumpAction.WasPressedThisFrame()) return;
        if (!IsGrounded()) return; 

        // Fiziksel zýplama
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
        // YENÝ: Zýpladýktan hemen sonra vücuda "esne ve büzüþ" tetikleyicisini gönder[cite: 89, 91]
        if (anim != null) anim.Jumped();
    }
    
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
    }
}