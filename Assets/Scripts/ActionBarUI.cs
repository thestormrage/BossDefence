using UnityEngine;
using UnityEngine.UI;

public class ActionBarUI : MonoBehaviour
{
    [System.Serializable]
    private class AbilitySlot<T> where T : MonoBehaviour, IAbilityCooldownUI
    {
        public Image icon;
        public Image cooldownOverlay;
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
    [SerializeField] private BossMovementController movementController;

    private static readonly Color ReadyColor = Color.white;
    private static readonly Color NotReadyColor = new Color(1f, 1f, 1f, 0.5f);

    private void Update()
    {
        fireBreathSlot.Refresh();
        groundSlamSlot.Refresh();
        chargeSlot.Refresh();

        if (jumpIcon != null && movementController != null)
        {
            jumpIcon.color = movementController.IsGrounded ? ReadyColor : NotReadyColor;
        }
    }
}