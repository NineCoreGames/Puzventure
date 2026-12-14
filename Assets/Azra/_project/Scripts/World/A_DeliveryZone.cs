using UnityEngine;

public class A_DeliveryZone : MonoBehaviour
{
    [SerializeField] private A_Round round;          // skoru Round tutuyor (W07)
    [SerializeField] private Transform returnPoint;  // kapi kapaliysa: yeni tur icin buraya don

    // YENI (W10): bir zil, bir parcacik patlamasi, yukselen bir "+5"
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private A_Popup popupPrefab;

    private AudioSource speaker;   // YENI (W10): bu objedeki hoparlor

    void Start()
    {
        speaker = GetComponent<AudioSource>();   // YENI (W10)
    }

    void OnTriggerEnter(Collider other)
    {
        // Who? - giren oyuncu mu, elinde tas var mi?
        A_PlayerCarry carry = other.GetComponent<A_PlayerCarry>();
        if (carry == null) return;
        if (!carry.IsCarrying()) return;

        // YENI: kutlamanin yeri - oyuncunun kafasinin ustu, gozun zaten oldugu yer
        Vector3 spot = other.transform.position + Vector3.up * 2.5f;
        bool wasOpen = round.GateOpen();   // YENI: kapi bu teslimattan once acik miydi?
        int total = 0;                     // YENI: bu teslimatin toplam puani

        // Act - butun taslari al, puanlarini Round'a ver, sil
        while (carry.IsCarrying())
        {
            A_Cargo cargo = carry.HandOver();
            int points = cargo.Points();
            round.AddPoints(points);
            total += points;               // YENI
            Destroy(cargo.gameObject);     // once kullan, sonra sil
        }

        // YENI: tek bir kutlama - zil, patlama, "+5"
        string message = "+" + total;
        if (!wasOpen && round.GateOpen()) message += "\nGate open!";
        speaker.PlayOneShot(deliverSound);
        Instantiate(burstPrefab, spot, Quaternion.identity);
        A_Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
        popup.Show(message);

        // kapi acildiysa oyuncu burada kalsin: kapidan cikabilir
        if (round.GateOpen()) return;

        // kapi hala kapali: yeni tur icin basa don
        if (returnPoint == null) return;
        Rigidbody rb = other.attachedRigidbody;
        rb.position = returnPoint.position;
        rb.linearVelocity = Vector3.zero;
    }
}