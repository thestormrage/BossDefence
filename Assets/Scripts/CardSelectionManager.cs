using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardSelectionManager : MonoBehaviour
{
    public static CardSelectionManager Instance { get; private set; }

    [Header("Card Pool")]
    public List<UpgradeCard> allAvailableCards; // Перетащите сюда все 12 карт в Инспекторе

    [Header("UI References")]
    public GameObject cardSelectionUI; // Панель (Canvas Group) с экраном выбора
    public Button[] cardButtons; // Массив из 3-х кнопок интерфейса
    public TextMeshProUGUI[] cardTitles;
    public TextMeshProUGUI[] cardDescriptions;

    public System.Action<UpgradeCard> OnCardSelected;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        cardSelectionUI.SetActive(false);
    }

    public void ShowCards()
    {
        cardSelectionUI.SetActive(true);
        Time.timeScale = 0f; // Ставим игру на паузу

        // Выбираем 3 случайные уникальные карты
        List<UpgradeCard> randomCards = GetRandomCards(3);

        for (int i = 0; i < cardButtons.Length; i++)
        {
            if (i < randomCards.Count)
            {
                UpgradeCard card = randomCards[i];
                cardTitles[i].text = card.cardName;
                cardDescriptions[i].text = card.description;

                // Сбрасываем старые слушатели и вешаем новый
                cardButtons[i].onClick.RemoveAllListeners();
                cardButtons[i].onClick.AddListener(() => SelectCard(card));
            }
        }
    }

    private void SelectCard(UpgradeCard selectedCard)
    {
        cardSelectionUI.SetActive(false);
        Time.timeScale = 1f; // Снимаем с паузы

        ApplyCardEffect(selectedCard);

        OnCardSelected?.Invoke(selectedCard);
    }

    private void ApplyCardEffect(UpgradeCard card)
    {
        // В будущем здесь будет обращение к скриптам способностей Дракона
        Debug.Log($"Применена карта: {card.cardName}. Эффект: {card.effectType} +{card.effectValue}");
    }

    private List<UpgradeCard> GetRandomCards(int count)
    {
        List<UpgradeCard> pool = new List<UpgradeCard>(allAvailableCards);
        List<UpgradeCard> picked = new List<UpgradeCard>();

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);
            picked.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return picked;
    }
}