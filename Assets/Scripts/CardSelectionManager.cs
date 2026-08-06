using System.Collections.Generic;
using UnityEngine;

public class CardSelectionManager : MonoBehaviour
{
    public static CardSelectionManager Instance { get; private set; }

    [Header("Card Pool")]
    public List<UpgradeCard> allAvailableCards; // Перетащите сюда все 12 карт в Инспекторе
    [SerializeField] private int optionsToShow = 3;

    [Header("Panel Root")]
    [SerializeField] private GameObject panelRoot;

    [Header("Dynamic Layout")]
    [SerializeField] private Transform optionsContainer; // объект с Layout Group
    [SerializeField] private CardOptionSlotUI slotPrefab;

    private readonly List<GameObject> spawnedSlots = new List<GameObject>();

    public System.Action<UpgradeCard> OnCardSelected;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void ShowCards()
    {
        ClearSlots();
        if (panelRoot != null) panelRoot.SetActive(true);

        Time.timeScale = 0f;
        
        // Выбираем 3 случайные уникальные карты
        List<UpgradeCard> randomCards = GetRandomCards(3);

        foreach (UpgradeCard option in randomCards)
        {
            CardOptionSlotUI slot = Instantiate(slotPrefab, optionsContainer);
            slot.Setup(option, SelectCard);
            spawnedSlots.Add(slot.gameObject);
        }

        
    }

    private void SelectCard(UpgradeCard selectedCard)
    {
        if (panelRoot != null) panelRoot.SetActive(false);
        ClearSlots();
        Time.timeScale = 1f;

        ApplyCardEffect(selectedCard);

        OnCardSelected?.Invoke(selectedCard);
    }

    private void ApplyCardEffect(UpgradeCard card)
    {
        if (RunCardEffects.Instance != null)
        {
            RunCardEffects.Instance.ApplyCard(card);
        }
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

    private void ClearSlots()
    {
        foreach (GameObject slot in spawnedSlots)
            Destroy(slot);
        spawnedSlots.Clear();
    }
}