using UnityEngine;

public class MobileCameraFollow : MonoBehaviour
{
    [Header("References")]
    public Transform boss;
    public Transform cameraTarget;

    [Header("Follow Settings")]
    public float pitch = 25f;
    public float distance = 10f;

    private void LateUpdate()
    {
        float yaw = boss.eulerAngles.y;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = cameraTarget.position + offset;
        transform.LookAt(cameraTarget.position);
    }
}