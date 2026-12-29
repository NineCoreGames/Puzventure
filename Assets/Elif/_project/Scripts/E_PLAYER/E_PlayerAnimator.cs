using UnityEngine;

public class E_PlayerAnimator : MonoBehaviour
{
    // Animator, Visual çocuğunda duruyor
    [SerializeField] private Animator animator;

    private Rigidbody rb;  // oyuncunun gövdesi, bu kökte

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // yerde ne kadar hızlı? yukarı-aşağıyı sayma
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    // E_PlayerJump zıplama anında bunu çağırır
    public void Jumped()
    {
        animator.SetTrigger("Jump");
    }
}