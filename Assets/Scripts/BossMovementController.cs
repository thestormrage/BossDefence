using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class BossMovementController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private CharacterController controller;
    private Camera mainCamera;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 2.0f;
    [SerializeField] private float gravityValue = -9.81f;

    private Vector3 playerVelocity; // Для хранения вертикальной скорости (прыжок + падение)
    private bool isGrounded;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        // 1. Проверяем, стоит ли Босс на земле
        isGrounded = controller.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
        {
            // Небольшая сила притяжения к земле, чтобы CharacterController 
            // стабильно определял, что мы стоим на поверхности
            playerVelocity.y = -2f;
        }

        // 2. Считываем ввод перемещения (WASD)
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal += 1f;

        if (Keyboard.current.wKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical -= 1f;

        Vector3 cameraForward = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection =
            cameraForward * vertical +
            cameraRight * horizontal;

        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        // Двигаем по горизонтали
        controller.Move(
            moveDirection *
            moveSpeed *
            Time.deltaTime);

        // 3. Обрабатываем прыжок на Пробел (Новый Input System)
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            // Формула физики для расчета стартовой скорости прыжка вверх
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravityValue);
        }

        // 4. Применяем гравитацию (скорость падения растет каждый кадр)
        playerVelocity.y += gravityValue * Time.deltaTime;

        // Двигаем по вертикали
        controller.Move(playerVelocity * Time.deltaTime);
    }
}