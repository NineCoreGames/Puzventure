using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    private Vector3 spawnPosition;
    private KeyItem carriedKey;
    private Rigidbody rb;
    private float originalMass;
    private AudioSource voice; // plays the courier's sounds
    private KeyItem copyKey;
    
    [SerializeField] private float keyAddedWeight = 5f; 
    [SerializeField] private AudioClip pickupSound; 

    private void Start()
    {
        spawnPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            originalMass = rb.mass;
        }
        voice = GetComponent<AudioSource>();
    }

    public void PickUpKey(KeyItem key)
    {
        carriedKey = key;
        if (rb != null)
        {
            rb.mass = originalMass + keyAddedWeight;
        }
        voice.PlayOneShot(pickupSound); // a short blip
    }

    public void LoseKey()
    {
        if (carriedKey != null)
        {
            carriedKey.ResetToPad(); 
            carriedKey = null;       
            if (rb != null)
            {
                rb.mass = originalMass;
            }
        }
    }

    public bool HasKey()
    {
        return carriedKey != null;
    }

    public KeyItem UseKey()
    {
        if (carriedKey != null)
        {
            Destroy(carriedKey.gameObject);
            copyKey = carriedKey;
            carriedKey = null;       
            if (rb != null)
            {
                rb.mass = originalMass; 
            }
        }

        return copyKey;
    }

    public void RespawnPlayer()
    {
        LoseKey();
        transform.position = spawnPosition;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
    public bool IsCarried()
    {
        return carriedKey != null;
    }
}