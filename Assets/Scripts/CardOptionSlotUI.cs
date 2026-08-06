using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CardOptionSlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bonusDescriptionText;
    [SerializeField] private Button selectButton;

    public void Setup(UpgradeCard data, Action<UpgradeCard> onSelected)
    {
        nameText.text = data.cardName;
        bonusDescriptionText.text = $"Эффект: {data.description}";

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => onSelected?.Invoke(data));
    }
}
