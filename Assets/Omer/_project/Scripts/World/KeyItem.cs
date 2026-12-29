using Puzventure.Omer;
using UnityEngine;
 

public class KeyItem : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Collider triggerCollider;
    private bool isPickedUp = false;
    private Spinner spinner;
    private Bobber bobber;
    [SerializeField] private string keyId = "DoorKey"; // DoorLock'taki Key Id ile aynı
    private KeyRing ring;

    private void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        triggerCollider = GetComponent<Collider>();
        spinner = GetComponent<Spinner>();
        bobber = GetComponent<Bobber>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isPickedUp && other.CompareTag("Player"))
        {
            PlayerStatus player = other.GetComponent<PlayerStatus>();
            if (player != null)
            {
                player.PickUpKey(this);
                ring = KeyRing.Find(other, true);
                if (ring != null) ring.Add(keyId);
                isPickedUp = true;
                triggerCollider.enabled = false;

                if (spinner != null) spinner.enabled = false;
                if (bobber != null) bobber.enabled = false;

                transform.SetParent(player.transform);
                transform.localPosition = new Vector3(0f, 2f, 0f);
                transform.localRotation = Quaternion.identity; 
            }
        }
    }

    public void ResetToPad()
    {
        if (ring != null) ring.TryUse(keyId, true);
        isPickedUp = false;
        transform.SetParent(null); 
        transform.position = startPosition; 
        transform.rotation = startRotation;
        triggerCollider.enabled = true; 

        if (spinner != null) spinner.enabled = true;
        if (bobber != null) bobber.enabled = true;
    }
    
    // Kilit açılınca taşınan anahtarı yok eder
    public void UseOnDoor()
    {
        PlayerStatus player = GetComponentInParent<PlayerStatus>();
        if (player != null) player.UseKey();
    }
}