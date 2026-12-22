using UnityEngine;
using System.Collections; 

public class FallingCube : MonoBehaviour
{
    [SerializeField] private float fallDelay = 1f;
    [SerializeField] private float hideDelay = 2f;     // eski destroyDelay
    [SerializeField] private float respawnDelay = 3f;  // kaç saniye sonra geri gelsin

    private Rigidbody rb;
    private Collider col;
    private Renderer[] renderers;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool isFalling;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
        startPos = transform.position;
        startRot = transform.rotation;
        rb.isKinematic = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            
            
            
            StartCoroutine(Fall());
        }
    }

    private IEnumerator Fall()
    {
        isFalling = true;
        yield return new WaitForSeconds(fallDelay);
        rb.isKinematic = false;                       // düşmeye başla

        yield return new WaitForSeconds(hideDelay);
        SetVisible(false);                            // gizle
        rb.linearVelocity = Vector3.zero;             // önce hızı sıfırla
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;                        // sonra kinematic yap
        transform.SetPositionAndRotation(startPos, startRot);

        yield return new WaitForSeconds(respawnDelay);
        SetVisible(true);                             // geri geldi
        isFalling = false;
    }
    
    private void SetVisible(bool on)
    {
        col.enabled = on;
        foreach (var r in renderers) r.enabled = on;
    }
}