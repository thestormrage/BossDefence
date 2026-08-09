using System.Collections;
using UnityEngine;

public class HudPlatformSwitcher : MonoBehaviour
{
    [Header("HUD Canvases")]
    [SerializeField] private GameObject pcHud;
    [SerializeField] private GameObject mobileHud;

    private void OnEnable()
    {
        pcHud.SetActive(false);
        mobileHud.SetActive(false);

        StartCoroutine(WaitAndSubscribe());
    }

    private IEnumerator WaitAndSubscribe()
    {
        while (PlatformManager.Instance == null)
            yield return null;

        if (PlatformManager.Instance.IsDetectionComplete)
        {
            ApplyHud(PlatformManager.Instance.IsMobile);
        }
        else
        {
            PlatformManager.Instance.OnPlatformDetected += ApplyHud;
        }
    }

    private void OnDisable()
    {
        if (PlatformManager.Instance != null)
            PlatformManager.Instance.OnPlatformDetected -= ApplyHud;
    }

    private void ApplyHud(bool isMobile)
    {
        pcHud.SetActive(!isMobile);
        mobileHud.SetActive(isMobile);
    }
}