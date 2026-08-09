using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class BossInputHandler : MonoBehaviour
{
    [Header("Movement Data")]
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    public event Action OnJump;
    public event Action OnFireBreath;
    public event Action OnGroundSlam;
    public event Action OnCharge;
    public event Action OnConfirmCard;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction fireBreathAction;
    private InputAction groundSlamAction;
    private InputAction chargeAction;
    private InputAction confirmCardAction;

    public string JumpKeyLabel => jumpAction.GetBindingDisplayString();
    public string FireBreathKeyLabel => fireBreathAction.GetBindingDisplayString();
    public string GroundSlamKeyLabel => groundSlamAction.GetBindingDisplayString();
    public string ChargeKeyLabel => chargeAction.GetBindingDisplayString();

    private Vector2 touchMoveInput = Vector2.zero;
    private bool isTouchDriving = false;

    private void Awake()
    {
        // Создаем действия ввода прямо в коде, чтобы не путаться в визуальном редакторе
        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("Dpad")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        lookAction = new InputAction("Look", binding: "<Mouse>/delta");

        jumpAction = new InputAction("Jump", binding: "<Keyboard>/space");
        fireBreathAction = new InputAction("FireBreath", binding: "<Keyboard>/1");
        groundSlamAction = new InputAction("GroundSlam", binding: "<Keyboard>/2");
        chargeAction = new InputAction("Charge", binding: "<Keyboard>/3");
        confirmCardAction = new InputAction("ConfirmCard", binding: "<Keyboard>/enter");

        // Подписываемся на события кнопок
        jumpAction.performed += ctx => TriggerAction(OnJump);
        fireBreathAction.performed += ctx => TriggerAction(OnFireBreath);
        groundSlamAction.performed += ctx => TriggerAction(OnGroundSlam);
        chargeAction.performed += ctx => TriggerAction(OnCharge);
        confirmCardAction.performed += ctx => TriggerAction(OnConfirmCard);
    }

    private void Update()
    {
        // Читаем оси перемещения и мыши каждый кадр
        //MoveInput = moveAction.ReadValue<Vector2>();
        //LookInput = lookAction.ReadValue<Vector2>();
        MoveInput = isTouchDriving ? touchMoveInput : moveAction.ReadValue<Vector2>();
        LookInput = lookAction.ReadValue<Vector2>();
    }

    public void TouchSetMoveInput(Vector2 input)
    {
        touchMoveInput = input;
        isTouchDriving = true;
    }

    public void TouchStopMoveInput()
    {
        touchMoveInput = Vector2.zero;
        isTouchDriving = false;
    }

    private void TriggerAction(Action actionEvent)
    {
        // Блокируем применение способностей (урон/прыжок), если кликнули по UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        actionEvent?.Invoke();
    }

    private void OnEnable()
    {
        moveAction.Enable(); lookAction.Enable(); jumpAction.Enable();
        fireBreathAction.Enable(); groundSlamAction.Enable(); chargeAction.Enable(); confirmCardAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable(); lookAction.Disable(); jumpAction.Disable();
        fireBreathAction.Disable(); groundSlamAction.Disable(); chargeAction.Disable(); confirmCardAction.Disable();
    }

    // --- ТОЧКИ ПОДКЛЮЧЕНИЯ TOUCH-КОНТРОЛОВ ---
    // В будущем просто перетащите этот скрипт в событие OnClick мобильных кнопок на Canvas
    public void TouchTriggerJump() => OnJump?.Invoke();
    public void TouchTriggerFireBreath() => OnFireBreath?.Invoke();
    public void TouchTriggerGroundSlam() => OnGroundSlam?.Invoke();
    public void TouchTriggerCharge() => OnCharge?.Invoke();

    // Для мобильного стика (вызывается из скрипта Floating Joystick)
    //public void TouchSetMoveInput(Vector2 input) => MoveInput = input;
}