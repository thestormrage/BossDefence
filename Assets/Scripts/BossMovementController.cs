using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BossInputHandler))] // Гарантируем, что оба скрипта висят на Боссе
public class BossMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravityValue = -9.81f;
    public float jumpHeight = 1.5f;

    private CharacterController controller;
    private BossInputHandler inputHandler;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    public bool IsGrounded => groundedPlayer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<BossInputHandler>(); // Получаем ссылку на твой скрипт ввода
    }

    private void OnEnable()
    {
        // Подписываемся на событие прыжка из BossInputHandler
        inputHandler.OnJump += HandleJump;
    }

    private void OnDisable()
    {
        // Отписываемся, чтобы избежать утечек памяти
        inputHandler.OnJump -= HandleJump;
    }

    private void Update()
    {
        // 1. Проверяем землю и сбрасываем вертикальную скорость
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        // 2. Читаем ввод перемещения из твоего BossInputHandler
        Vector2 input = inputHandler.MoveInput;
        Vector3 move = new Vector3(input.x, 0, input.y);

        // Чтобы Босс двигался относительно того, куда он повернут (если ты вращаешь его мышкой)
        move = transform.TransformDirection(move);

        // Двигаем CharacterController
        controller.Move(move * Time.deltaTime * moveSpeed);

        // 3. Применяем гравитацию
        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    private void HandleJump()
    {
        // Прыгаем только если стоим на земле
        if (groundedPlayer)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        }
    }
}