using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class BossCameraController : MonoBehaviour
{
    [Header("References")]
    public Transform boss;
    public Transform cameraTarget;

    [Header("Rotation")]
    public float mouseSensitivity = 0.15f;
    public float minPitch = -20f;
    public float maxPitch = 70f;

    [Header("Zoom")]
    public float zoomSpeed = 0.05f;
    public float minDistance = 5f;
    public float maxDistance = 20f;

    private float yaw;
    private float pitch = 20f;
    private float distance = 10f;

    private void Start()
    {
        yaw = boss.eulerAngles.y;
    }

    private void Update()
    {
        HandleZoom();
        //HandleMouseRotation();

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return; // Прерываем выполнение! Не блокируем курсор и не атакуем
        }

        HandleMouseRotation();
        HandleCursor();
    }

    private void LateUpdate()
    {
        UpdateCameraPosition();
    }

    private void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    private void HandleMouseRotation()
    {
        bool leftMouse = Mouse.current.leftButton.isPressed;
        bool rightMouse = Mouse.current.rightButton.isPressed;

        if (!leftMouse && !rightMouse)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Если зажата ПКМ, вращаем и персонажа
        if (rightMouse)
        {
            boss.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }

    private void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = cameraTarget.position + offset;
        transform.LookAt(cameraTarget.position);
    }

    private void HandleCursor()
    {
        bool mouseHeld =
            Mouse.current.leftButton.isPressed ||
            Mouse.current.rightButton.isPressed;

        if (mouseHeld)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}