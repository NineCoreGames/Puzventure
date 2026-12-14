using UnityEngine;

public class N_DeliveryZone : MonoBehaviour
{
    [SerializeField] private int requiredCargo = 2;
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private N_Popup popupPrefab;

    private AudioSource speaker;
    private bool completed = false;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (completed) return;

        N_PlayerCarry carry =
            other.GetComponentInParent<N_PlayerCarry>();

        if (carry == null) return;
        if (carry.CargoCount() < requiredCargo) return;

        completed = true;

        int totalPoints = 0;
        Vector3 spot = carry.transform.position + Vector3.up * 2f;

        for (int i = 0; i < requiredCargo; i++)
        {
            N_Cargo cargo = carry.HandOver();

            if (cargo == null) continue;

            totalPoints += cargo.Points();

            Destroy(cargo.gameObject);
        }

        if (speaker != null && deliverSound != null)
            speaker.PlayOneShot(deliverSound);

        if (burstPrefab != null)
            Instantiate(burstPrefab, spot, Quaternion.identity);

        if (popupPrefab != null)
        {
            N_Popup popup = Instantiate(
                popupPrefab, spot, Quaternion.identity);

            popup.Show("+" + totalPoints);
        }

        carry.GetComponent<N_PlayerMove>().enabled = false;
        carry.GetComponent<N_PlayerJump>().enabled = false;

        Debug.Log("LEVEL COMPLETED!");
    }
}