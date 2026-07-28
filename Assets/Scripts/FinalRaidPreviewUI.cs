using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FinalRaidPreviewUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private TextMeshProUGUI compositionText;
    [SerializeField] private Button continueButton;

    private WaveManager waveManager;

    // Метод вызывается из WaveManager перед финальной волной
    public void ShowPreview(RaidComposition finalRaid, WaveManager manager)
    {
        waveManager = manager;

        // Формируем текст состава финального рейда
        compositionText.text = $"СОСТАВ ФИНАЛЬНОГО РЕЙДА:\n\n" +
                               $"Танки: {finalRaid.tanksCount}\n" +
                               $"Хилеры: {finalRaid.healersCount}\n" +
                               $"Мили-DD: {finalRaid.meleeDDCount}\n" +
                               $"Ренж-DD: {finalRaid.rangedDDCount}";

        // Ставим игру на паузу и показываем панель
        Time.timeScale = 0f;
        previewPanel.SetActive(true);

        // Назначаем действие на кнопку
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(OnContinueClicked);
    }

    private void OnContinueClicked()
    {
        // Скрываем панель превью
        previewPanel.SetActive(false);

        Time.timeScale = 1f;

        // Возвращаем управление в WaveManager для открытия экрана выбора 3-й карты
        waveManager.OpenCardSelection();
    }
}