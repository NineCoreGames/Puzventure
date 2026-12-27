using UnityEngine;

public class N_DeliveryZone : MonoBehaviour
{
    [SerializeField] private int requiredCargo = 2;
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private N_Popup popupPrefab;
    [SerializeField] private CastleDoor finishDoor;

    private AudioSource speaker;
    private N_Round round;
    private bool completed = false;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
        round = FindFirstObjectByType<N_Round>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (completed) return;

        N_PlayerCarry carry =
            collision.collider.GetComponentInParent<N_PlayerCarry>();

        if (carry == null) return;
        if (carry.CargoCount() < requiredCargo) return;

        if (finishDoor == null)
        {
            Debug.LogError("Finish Door atanmamis!");
            return;
        }

        int totalPoints = 0;
        Vector3 spot = carry.transform.position + Vector3.up * 2f;

        for (int i = 0; i < requiredCargo; i++)
        {
            N_Cargo cargo = carry.HandOver();

            if (cargo == null) return;

            totalPoints += cargo.Points();
            Destroy(cargo.gameObject);
        }

        completed = true;

        if (round != null)
            round.AddPoints(totalPoints);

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

        finishDoor.Open();

        Debug.Log("Teslimat basarili! Puan: " + totalPoints);
    }
}