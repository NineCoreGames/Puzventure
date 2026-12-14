using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] private GameObject solidDoor;
    // new: a sound, a burst of particles, a rising "+3"
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private Popup popupPrefab;
    private bool isOpen = false;
    private AudioSource speaker; // new: on this same object
    

    void Start()
    {
        speaker = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isOpen || !other.CompareTag("Player")) return;

        PlayerStatus player = other.GetComponent<PlayerStatus>();
        
        if (player != null)
        {
            if (player.HasKey()) 
            {
                OpenDoor();
                KeyItem carriedKey=player.UseKey();
                Vector3 spot = carriedKey.transform.position;
                speaker.PlayOneShot(deliverSound);
                Instantiate(burstPrefab, spot, Quaternion.identity);
                Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
                popup.Show("Kapı kilidi açıldı.");
            }
            else
            {
                Debug.Log("Kapı kilitli! Önce anahtarı bulmalısın.");
            }
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        solidDoor.SetActive(false); 
        Debug.Log("Kapı açıldı! Bölüm tamamlandı!");
    }
}