using UnityEngine;
using UnityEngine.UI;

public class LairUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject lairCanvas; // Корневой объект Canvas (или его конкретная панель)
    [SerializeField] private Button startRunButton;
    [SerializeField] private BossMovementController bossMovementController; // Опционально, для блокировки движения

    private void Awake()
    {
        if (startRunButton != null)
        {
            startRunButton.onClick.AddListener(OnStartRunButtonClicked);
        }
    }

    private void OnEnable()
    {
        if (RunStateManager.Instance != null)
        {
            RunStateManager.Instance.OnStateChanged += HandleStateChanged;

            // Сразу применяем текущее состояние при старте сцены,
            // иначе до первого реального перехода Canvas может быть виден/скрыт неправильно
            HandleStateChanged(RunStateManager.Instance.CurrentState, RunStateManager.Instance.CurrentState);
        }
        else
        {
            Debug.LogWarning("LairUI: RunStateManager.Instance ещё не создан на момент OnEnable.");
        }
    }

    private void OnDisable()
    {
        if (RunStateManager.Instance != null)
        {
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
        }
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        bool isLair = (newState == RunState.Lair);

        if (lairCanvas != null)
        {
            lairCanvas.SetActive(isLair);
        }

        // Блокируем движение Босса, пока мы в Логове
        if (bossMovementController != null)
        {
            bossMovementController.enabled = !isLair;
        }
    }

    public void OnStartRunButtonClicked()
    {
        if (RunStateManager.Instance != null)
        {
            //RunStateManager.Instance.StartNewRun();
            RunStateManager.Instance.ChangeState(RunState.ThreatSelection);
            lairCanvas.SetActive(false);
        }
    }
}