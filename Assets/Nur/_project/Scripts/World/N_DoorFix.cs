using UnityEngine;

[RequireComponent(typeof(CastleDoor))]
public class N_DoorFix : MonoBehaviour
{
    [Header("Door Settings")]
    public float closedAngle = 55f;
    public float openedAngle = 85f;

    private CastleDoor door;
    private float progress;

    void Start()
    {
        door = GetComponent<CastleDoor>();
        progress = door.startOpen ? 1f : 0f;
    }

    void LateUpdate()
    {
        if (door.leftHinge == null ||
            door.rightHinge == null)
            return;

        float target = door.IsOpen ? 1f : 0f;

        progress = Mathf.MoveTowards(
            progress,
            target,
            Time.deltaTime / Mathf.Max(door.openDuration, 0.05f)
        );

        float smooth = Mathf.SmoothStep(0f, 1f, progress);

        float angle = -closedAngle + openedAngle * smooth;

        door.leftHinge.localRotation =
            Quaternion.Euler(0f, angle, 0f);

        door.rightHinge.localRotation =
            Quaternion.Euler(0f, -angle, 0f);
    }
}