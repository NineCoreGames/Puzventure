using UnityEngine;

public class A_PlayerAnimator : MonoBehaviour
{
    // Animator, Visual child'inda duruyor
    [SerializeField] private Animator animator;

    private Rigidbody rb;   // oyuncunun govdesi, bu kokte

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // zemin uzerinde ne kadar hizli? yukari-asagiyi sayma
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    // A_PlayerJump bunu tekme aninda cagiracak (Adim 3)
    public void Jumped()
    {
        animator.SetTrigger("Jump");
    }
}