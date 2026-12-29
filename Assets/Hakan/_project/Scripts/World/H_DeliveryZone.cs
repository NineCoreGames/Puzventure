using UnityEngine;

public class H_DeliveryZone : MonoBehaviour
{
    [SerializeField] private H_Round round;
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private H_Popup popupPrefab;

    private AudioSource speaker;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        H_PlayerCarry carry = other.GetComponent<H_PlayerCarry>();
        if (carry == null) return;
        if (!carry.IsCarrying()) return;

        H_Cargo[] cargos = carry.HandOverAll();
        if (cargos.Length == 0) return;

        int totalPoints = 0;
        Vector3 spot = cargos[0].transform.position;

        foreach (H_Cargo cargo in cargos)
        {
            totalPoints += cargo.Points();
            Destroy(cargo.gameObject);
        }

        if (round != null) round.AddPoints(totalPoints);

        if (speaker != null && deliverSound != null)
            speaker.PlayOneShot(deliverSound);

        if (burstPrefab != null)
            Instantiate(burstPrefab, spot, Quaternion.identity);

        if (popupPrefab != null)
        {
            H_Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
            popup.Show("+" + totalPoints);
        }
    }
}