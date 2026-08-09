using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BossInputHandler))]
public class MobileMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravityValue = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Rotation (инерция доворота к направлению джойстика)")]
    [Tooltip("Скорость доворота в градусах в секунду")]
    public float rotationSpeedDegrees = 360f;

    private CharacterController controller;
    private BossInputHandler inputHandler;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    public bool IsGrounded => groundedPlayer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<BossInputHandler>();
    }

    private void OnEnable()
    {
        inputHandler.OnJump += HandleJump;
    }

    private void OnDisable()
    {
        inputHandler.OnJump -= HandleJump;
    }

    private void Update()
    {
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        Vector2 input = inputHandler.MoveInput;

        // Мировые координаты напрямую от джойстика — без TransformDirection
        Vector3 moveDirection = new Vector3(input.x, 0, input.y);

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            if (moveDirection.magnitude > 1f)
                moveDirection.Normalize();

            controller.Move(moveDirection * moveSpeed * Time.deltaTime);

            // Плавный доворот к направлению движения (инерция, не snap)
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeedDegrees * Time.deltaTime
            );
        }

        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    private void HandleJump()
    {
        if (groundedPlayer)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        }
    }
}