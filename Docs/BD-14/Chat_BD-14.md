# История обсуждения и реализации задачи BD-14: Карта угроз и рейдовые модификаторы (Risk vs Reward)

## 📋 Обзор задачи (BD-14)
**Цель:** Внедрить систему «Риск против Награды» (Threat Map / Risk vs Reward) для мета-прогрессии между забегами вместо банального процентного увеличения характеристик врагов.

---

## 🎯 Основная концепция дизайна

### 1. Угрозы (Risk)
Модифицируют поведение врагов, заставляя игрока адаптировать тактику:
* **Осада Гномов (`ExplosiveTanks`):** Танки при смерти взрываются и наносят AoE-урон вокруг себя. Игрок должен отпрыгивать «Рывком» при уничтожении танка.
* **Эльфийская Месть (`VengefulHealers`):** Лекари при смерти оставляют лужу исцеления (`HealingZone`), которая регулярно лечит находящихся в ней героев. Игрок должен выбивать врагов из зоны способности «Ground Slam» или оттягивать их.

### 2. Стартовые Награды (Reward)
Компенсируют повышенную сложность забега:
* **Древнее Знание (`ExtraStartCard`):** Выбор дополнительной карты улучшения перед стартом 1-й волны.
* **Толстая Чешуя (`BonusMaxHealth`):** +30% к максимальному запасу здоровья Дракона на весь забег.

---

## 🏗 Архитектура и реализованные компоненты

### 1. `ThreatData.cs` (ScriptableObject)
Определяет конфигурацию угрозы и награды.
```csharp
using UnityEngine;

public enum ThreatType
{
    None,
    ExplosiveTanks,
    VengefulHealers
}

public enum BonusType
{
    None,
    ExtraStartCard,
    BonusMaxHealth
}

[CreateAssetMenu(fileName = "New Threat", menuName = "BossDefence/Threat Data")]
public class ThreatData : ScriptableObject
{
    [Header("Threat Configuration")]
    public string threatName;
    [TextArea] public string threatDescription;
    public ThreatType threatType;

    [Header("Reward Configuration")]
    public string bonusName;
    [TextArea] public string bonusDescription;
    public BonusType bonusType;
}
```

---

### 2. `RunModifierManager.cs` (DontDestroyOnLoad Singleton + PlayerPrefs)
Отвечает за сохранение и передачу выбранных модификаторов между перезагрузками сцен.

```csharp
using UnityEngine;

public class RunModifierManager : MonoBehaviour
{
    public static RunModifierManager Instance { get; private set; }

    [Header("Current Modifiers")]
    public ThreatType currentThreatType = ThreatType.None;
    public BonusType currentBonusType = BonusType.None;

    public ThreatType CurrentThreat => currentThreatType;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Загрузка сохраненных модификаторов из PlayerPrefs при перезапуске сцены
            if (PlayerPrefs.HasKey("CurrentThreat"))
                currentThreatType = (ThreatType)PlayerPrefs.GetInt("CurrentThreat");
            if (PlayerPrefs.HasKey("CurrentBonus"))
                currentBonusType = (BonusType)PlayerPrefs.GetInt("CurrentBonus");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetThreat(ThreatData threat)
    {
        if (threat != null)
        {
            currentThreatType = threat.threatType;
            currentBonusType = threat.bonusType;
        }
    }

    public bool IsThreatActive(ThreatType type)
    {
        return currentThreatType == type;
    }

    public bool IsBonusActive(BonusType type)
    {
        return currentBonusType == type;
    }
}
```

---

### 3. `ThreatMapUI.cs` (Интерфейс выбора угрозы)
Генерирует варианты угроз и сохраняет выбор в `PlayerPrefs`.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ThreatMapUI : MonoBehaviour
{
    public static ThreatMapUI Instance { get; private set; }

    private List<ThreatData> generatedOptions = new List<ThreatData>();
    private bool isVisible = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowThreatMap()
    {
        isVisible = true;
        Time.timeScale = 0f; // Пауза
        GenerateOptions();
    }

    private void GenerateOptions()
    {
        generatedOptions.Clear();

        // Опция 1: Взрывные танки + Доп. Карта
        ThreatData option1 = ScriptableObject.CreateInstance<ThreatData>();
        option1.threatName = "Осада Гномов";
        option1.threatDescription = "Танки взрываются при смерти.";
        option1.threatType = ThreatType.ExplosiveTanks;
        option1.bonusName = "Древнее Знание";
        option1.bonusDescription = "+1 Случайная Карта на старте";
        option1.bonusType = BonusType.ExtraStartCard;
        generatedOptions.Add(option1);

        // Опция 2: Мстительные хилеры + Бонус ХП
        ThreatData option2 = ScriptableObject.CreateInstance<ThreatData>();
        option2.threatName = "Эльфийская Месть";
        option2.threatDescription = "Хилеры оставляют лужи исцеления.";
        option2.threatType = ThreatType.VengefulHealers;
        option2.bonusName = "Толстая Чешуя";
        option2.bonusDescription = "+30% Максимального Здоровья";
        option2.bonusType = BonusType.BonusMaxHealth;
        generatedOptions.Add(option2);
    }

    public void SelectThreat(ThreatData threat)
    {
        if (RunModifierManager.Instance == null)
        {
            GameObject managerObj = new GameObject("RunModifierManager");
            managerObj.AddComponent<RunModifierManager>();
        }

        RunModifierManager.Instance.SetThreat(threat);

        // Сохраняем в PlayerPrefs для надежности при перезагрузке сцены
        PlayerPrefs.SetInt("CurrentThreat", (int)threat.threatType);
        PlayerPrefs.SetInt("CurrentBonus", (int)threat.bonusType);
        PlayerPrefs.Save();

        isVisible = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        if (!isVisible) return;

        int width = 300;
        int height = 180;
        int startX = (Screen.width - (width * generatedOptions.Count + 20 * (generatedOptions.Count - 1))) / 2;
        int startY = Screen.height / 2 - height / 2;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
        GUI.Label(new Rect(0, startY - 60, Screen.width, 50), "ВЫБЕРИТЕ СЛЕДУЮЩУЮ УГРОЗУ", titleStyle);

        for (int i = 0; i < generatedOptions.Count; i++)
        {
            ThreatData option = generatedOptions[i];
            Rect rect = new Rect(startX + i * (width + 20), startY, width, height);

            GUILayout.BeginArea(rect, GUI.skin.box);
            GUILayout.Label($"<b>{option.threatName}</b>", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true, fontSize = 16 });
            GUILayout.Space(10);
            GUILayout.Label($"<color=red>Угроза:</color> {option.threatDescription}", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
            GUILayout.Space(10);
            GUILayout.Label($"<color=green>Награда:</color> {option.bonusDescription}", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Выбрать эту угрозу", GUILayout.Height(40)))
            {
                SelectThreat(option);
                return; // Предотвращает ошибки OnGUI Layout/Repaint
            }
            GUILayout.EndArea();
        }
    }
}
```

---

### 4. `HealingZone.cs`
Периодическая зона лечения от Мстительных лекарей.

```csharp
using UnityEngine;

public class HealingZone : MonoBehaviour
{
    public float healAmount = 15f;
    public float healInterval = 1f;
    public float radius = 4f;
    public float lifetime = 5f;

    private float nextHealTime;

    private void Start()
    {
        Destroy(gameObject, lifetime);
        nextHealTime = Time.time + healInterval;

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(visual.GetComponent<Collider>());
        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(radius * 2, 0.1f, radius * 2);

        Renderer rend = visual.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = new Color(0, 1, 0, 0.3f);
        }
    }

    private void Update()
    {
        if (Time.time >= nextHealTime)
        {
            nextHealTime = Time.time + healInterval;
            HealEnemiesInRange();
        }
    }

    private void HealEnemiesInRange()
    {
        int healedCount = 0;
        foreach (Health hero in HeroRegistry.ActiveHeroes)
        {
            if (hero != null && hero.currentHealth > 0 && hero.currentHealth < hero.maxHealth)
            {
                if (Vector3.Distance(transform.position, hero.transform.position) <= radius)
                {
                    hero.Heal(healAmount);
                    healedCount++;
                }
            }
        }
    }
}
```

---

## 🛠 История отладки и решённые проблемы

1. **Проблема OnGUI Layout/Repaint:**
   - *Симптом:* При клике на кнопку выбора ничего не происходило.
   - *Причина:* В фазе `OnGUI` изменение `isVisible` и моментальный вызов `LoadScene` вызывают исключение `ArgumentException` несовпадения элементов интерфейса между фазами `Layout` и `Repaint`.
   - *Решение:* Добавлен немедленный `return;` в блоке обработки нажатия кнопки `GUILayout.Button`.

2. **Сброс модификаторов при перезагрузке сцены:**
   - *Симптом:* Выбор угрозы срабатывал 1 раз, а после перезагрузки модификатор терялся.
   - *Причина:* Экземпляры `ThreatData`, созданные через `ScriptableObject.CreateInstance`, уничтожались сборщиком мусора при вызове `SceneManager.LoadScene`.
   - *Решение:*
     1. Хранение `ThreatType` и `BonusType` в виде простых `enum` в `RunModifierManager`.
     2. Сохранение значений в `PlayerPrefs` (`CurrentThreat`, `CurrentBonus`) при выборе и их считывание в `Awake` у `RunModifierManager`.

---

## 📌 Инструкция по настройке в Unity
1. Создать пустой объект **`RunModifierManager`** и добавить на него `RunModifierManager.cs`.
2. Создать пустой объект **`ThreatMapUI`** и добавить на него `ThreatMapUI.cs`.
3. Убедиться, что в `GameOverManager.cs` кнопка "Новая попытка" вызывается корректно.
