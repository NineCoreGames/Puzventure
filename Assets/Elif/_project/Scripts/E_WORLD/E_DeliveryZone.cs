using UnityEngine;

public class E_DeliveryZone : MonoBehaviour
{
    [SerializeField] private E_Round round;
    [SerializeField] private GameObject gate;
    [SerializeField] private int required = 3;
    // yeni: bir ses, bir patlama, yükselen bir "+3"
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private E_Popup popupPrefab;

    private int delivered;
    private AudioSource speaker;  // yeni: bu objenin hoparlörü

    void Start()
    {
        speaker = GetComponent<AudioSource>();  // yeni
    }

    void OnTriggerEnter(Collider other)
    {
        E_PlayerCarry carry = other.GetComponent<E_PlayerCarry>();
        if (carry == null) return;

        while (carry.IsCarrying())
        {
            E_Cargo cargo = carry.HandOver();
            int points = cargo.Points();  // yeni: puanı iki kere kullanacağız
            round.AddPoints(points);
            delivered++;

            // yeni: rünün olduğu yerde kutla
            Vector3 spot = cargo.transform.position;
            speaker.PlayOneShot(deliverSound);
            Instantiate(burstPrefab, spot, Quaternion.identity);
            E_Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
            popup.Show("+" + points);

            Destroy(cargo.gameObject);  // en son: konumunu kullandıktan sonra sil
        }

        if (gate != null && delivered >= required)
            gate.SetActive(false);
    }
}