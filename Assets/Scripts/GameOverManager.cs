using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    [Header("Player Reference")]
    [SerializeField] private Health playerHealth;

    private void Start()
    {
        // Убеждаемся, что панели выключены на старте
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);

        // Подписываемся на смерть Дракона
        if (playerHealth != null)
        {
            playerHealth.OnDeath += ShowDefeat;
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= ShowDefeat;
        }
    }

    public void ShowVictory()
    {
        Time.timeScale = 0f; // Ставим игру на паузу
        victoryPanel.SetActive(true);
    }

    private void ShowDefeat()
    {
        Time.timeScale = 0f; // Ставим игру на паузу
        defeatPanel.SetActive(true);
    }

    // Этот метод нужно назначить в событие OnClick кнопок "Новая попытка"
    public void RestartGame()
    {
        Time.timeScale = 1f; // Обязательно возвращаем время в норму
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}