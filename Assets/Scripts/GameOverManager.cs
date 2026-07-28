using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    [Header("Player Reference")]
    [SerializeField] private Health playerHealth;

    private void Start()
    {
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);

        // Смерть Босса — это событие геймплея, а не UI.
        // Мы не показываем панель напрямую, а сообщаем об этом в RunStateManager.
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandleBossDeath;
        }
    }

    private void OnEnable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandleBossDeath;
        }
    }

    private void HandleBossDeath()
    {
        RunStateManager.Instance.ChangeState(RunState.Defeat);
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        bool isVictory = (newState == RunState.Victory);
        bool isDefeat = (newState == RunState.Defeat);

        victoryPanel.SetActive(isVictory);
        defeatPanel.SetActive(isDefeat);

        Time.timeScale = (isVictory || isDefeat) ? 0f : 1f;
    }

    // Назначь на кнопку "Новая попытка" / "В Логово" на ОБЕИХ панелях
    public void OnReturnToLairClicked()
    {
        Time.timeScale = 1f;
        RunStateManager.Instance.ReturnToLair();
    }
}