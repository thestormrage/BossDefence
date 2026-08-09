using System.Collections;
using UnityEngine;

public class MovementPlatformSwitcher : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private BossMovementController pcMovement;
    [SerializeField] private MobileMovementController mobileMovement;

    [Header("Camera")]
    [SerializeField] private BossCameraController pcCamera;
    [SerializeField] private MobileCameraFollow mobileCamera;

    private void OnEnable()
    {
        pcMovement.enabled = false;
        mobileMovement.enabled = false;
        pcCamera.enabled = false;
        mobileCamera.enabled = false;

        StartCoroutine(WaitAndSubscribe());
    }

    private IEnumerator WaitAndSubscribe()
    {
        while (PlatformManager.Instance == null)
            yield return null;

        if (PlatformManager.Instance.IsDetectionComplete)
        {
            ApplyControls(PlatformManager.Instance.IsMobile);
        }
        else
        {
            PlatformManager.Instance.OnPlatformDetected += ApplyControls;
        }
    }

    private void OnDisable()
    {
        if (PlatformManager.Instance != null)
            PlatformManager.Instance.OnPlatformDetected -= ApplyControls;
    }

    private void ApplyControls(bool isMobile)
    {
        pcMovement.enabled = !isMobile;
        mobileMovement.enabled = isMobile;
        pcCamera.enabled = !isMobile;
        mobileCamera.enabled = isMobile;
    }
}