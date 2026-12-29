using UnityEngine;


namespace Puzventure.Gokturk
{
    public class Slippery : MonoBehaviour
{
    // 1 = normal ground, 0.04 = ice: hardly any grip
    [SerializeField] private float grip = 0.04f;

    // Detect: something starts touching this surface
    void OnCollisionEnter(Collision hit)
    {
    PlayerMove move = hit.gameObject.GetComponent<PlayerMove>();
    Debug.Log(hit.gameObject.name + " touched ice, PlayerMove found: " + (move != null) + ", grip: " + grip);

    if (move != null) move.SetGrip(grip);
    }

    // Detect: it stops touching this surface
    void OnCollisionExit(Collision hit)
    {
        PlayerMove move = hit.collider.GetComponent<PlayerMove>();
        if (move != null) move.SetGrip(1f); // full grip again
    }

}
}
