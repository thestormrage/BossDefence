using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using YG;

public class PlatformManager : MonoBehaviour
{
    [SerializeField] private float sdkTimeoutSeconds = 5f;

    public static PlatformManager Instance { get; private set; }

    public bool IsMobile { get; private set; }
    public bool IsDetectionComplete { get; private set; }

    public event Action<bool> OnPlatformDetected;

    private bool resolved;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        if (Instance != this) return;

        if (YG2.isSDKEnabled)
        {
            DetectFromSdk();
        }
        else
        {
            YG2.onGetSDKData += DetectFromSdk;
            StartCoroutine(SdkTimeoutFallback());
        }
    }

    private void OnDisable()
    {
        YG2.onGetSDKData -= DetectFromSdk;
    }

    private IEnumerator SdkTimeoutFallback()
    {
        yield return new WaitForSeconds(sdkTimeoutSeconds);

        if (!resolved)
        {
            Debug.LogWarning("<color=orange>PlatformManager: SDK не ответил вовремя, используется fallback по Touchscreen/Mouse.</color>");
            ApplyResult(DetectByFallback());
        }
    }

    private void DetectFromSdk()
    {
        if (resolved) return;

        YG2.onGetSDKData -= DetectFromSdk;

        // isMobile и isTablet оба трактуются как "мобильный" UI по решению из концепт-документа
        bool isMobile = YG2.envir.isMobile || YG2.envir.isTablet;
        ApplyResult(isMobile);
    }

    private bool DetectByFallback()
    {
        bool hasTouch = Touchscreen.current != null;
        bool hasMouse = Mouse.current != null;
        return hasTouch && !hasMouse;
    }

    private void ApplyResult(bool isMobile)
    {
        if (resolved) return;
        resolved = true;

        IsMobile = isMobile;
        IsDetectionComplete = true;

        if (isMobile)
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }

        Debug.Log($"<color=cyan>PlatformManager: определена платформа — {(isMobile ? "Mobile" : "PC")}</color>");
        OnPlatformDetected?.Invoke(isMobile);
    }
}