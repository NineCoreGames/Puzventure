using UnityEngine;

public class H_PlayerAnimator : MonoBehaviour
{
    // Animator'ýmýz Visual adlý alt objede duruyor, onu buraya baðlayacaðýz[cite: 81, 82]
    [SerializeField] private Animator animator;

    // Karakterin fiziksel bedeni (Ana Player objesinde)[cite: 81, 82]
    private Rigidbody rb;

    void Start()
    {
        // Kod çalýþýnca bedeni bul[cite: 81, 82]
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Karakterin o anki hýzýný al (Hocanýn W09 kodlarý)[cite: 81, 82]
        Vector3 v = rb.linearVelocity;

        // Yukarý/aþaðý düþme (Y) hýzýný sýfýrla, çünkü düþmek veya zýplamak yürümek deðildir![cite: 81, 82]
        v.y = 0f;

        // Sadece yatay hýzýmýzýn büyüklüðünü al ve Animator'daki MoveSpeed'e gönder[cite: 81, 82]
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    // Birazdan zýplama scriptine baðlayacaðýmýz fonksiyon[cite: 81, 82]
    public void Jumped()
    {
        animator.SetTrigger("Jump");
    }
}

