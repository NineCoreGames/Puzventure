using UnityEngine;

public class N_PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        animator.SetFloat("N_MoveSpeed", v.magnitude);
    }

    public void Jumped()
    {
        animator.SetTrigger("N_Jump");
    }
}