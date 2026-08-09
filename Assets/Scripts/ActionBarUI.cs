using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ActionBarUI : MonoBehaviour
{
    [System.Serializable]
    private class AbilitySlot<T> where T : MonoBehaviour, IAbilityCooldownUI
    {
        public Image icon;
        public Image cooldownOverlay;
        public TMP_Text keyLabel;
        public T abilitySource;

        public void Refresh()
        {
            if (abilitySource == null) return;

            float progress = abilitySource.CooldownProgress01;

            if (cooldownOverlay != null)
                cooldownOverlay.fillAmount = 1f - progress;

            if (icon != null)
                icon.color = abilitySource.IsReady ? ReadyColor : NotReadyColor;
        }

        private static readonly Color ReadyColor = Color.white;
        private static readonly Color NotReadyColor = new Color(1f, 1f, 1f, 0.5f);
    }

    [Header("Fire Breath")]
    [SerializeField] private AbilitySlot<BossFireBreath> fireBreathSlot;

    [Header("Ground Slam")]
    [SerializeField] private AbilitySlot<BossGroundSlam> groundSlamSlot;

    [Header("Charge")]
    [SerializeField] private AbilitySlot<BossCharge> chargeSlot;

    [Header("Jump (без кулдауна)")]
    [SerializeField] private Image jumpIcon;
    [SerializeField] private TMP_Text jumpKeyLabel;
    //[SerializeField] private BossMovementController movementController;
    [SerializeField] private CharacterController characterController;

    [Header("Input Reference")]
    [SerializeField] private BossInputHandler inputHandler;

    private static readonly Color ReadyColor = Color.white;
    private static readonly Color NotReadyColor = new Color(1f, 1f, 1f, 0.5f);

    private void Start()
    {
        // Подписи клавиш не нужно обновлять каждый кадр — байндинг меняется редко
        if (inputHandler == null) return;

        if (fireBreathSlot.keyLabel != null) fireBreathSlot.keyLabel.text = inputHandler.FireBreathKeyLabel;
        if (groundSlamSlot.keyLabel != null) groundSlamSlot.keyLabel.text = inputHandler.GroundSlamKeyLabel;
        if (chargeSlot.keyLabel != null) chargeSlot.keyLabel.text = inputHandler.ChargeKeyLabel;
        if (jumpKeyLabel != null) jumpKeyLabel.text = inputHandler.JumpKeyLabel;
    }

    private void Update()
    {
        fireBreathSlot.Refresh();
        groundSlamSlot.Refresh();
        chargeSlot.Refresh();

        //if (jumpIcon != null && movementController != null)
        //{
        //    jumpIcon.color = movementController.IsGrounded ? ReadyColor : NotReadyColor;
        //}
        if (jumpIcon != null && characterController != null)
        {
            jumpIcon.color = characterController.isGrounded ? ReadyColor : NotReadyColor;
        }
    }
}