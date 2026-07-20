using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public struct RaidComposition
{
    public string raidName;
    public int tanksCount;
    public int healersCount;
    public int meleeDDCount;
    public int rangedDDCount;
}

public class WaveManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject tankPrefab;
    [SerializeField] private GameObject healerPrefab;
    [SerializeField] private GameObject meleeDDPrefab;
    [SerializeField] private GameObject rangedDDPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Raid Stages")]
    [SerializeField] private RaidComposition[] raids;

    private int currentRaidIndex = 0;
    private int aliveEnemiesCount = 0;
    private bool isRaidActive = false;
    private bool isSelectingCard = false; // Блокирует пробел во время паузы с картами

    private void Start()
    {
        Debug.Log("<color=cyan>WaveManager готов. Нажмите ПРОБЕЛ для запуска первого рейда.</color>");
    }

    private void Update()
    {
        // Пробел сработает только для первого рейда (или если мы решим ручной запуск между волнами)
        // Защита: нельзя запустить рейд, если он уже идет, или если на экране висят карты
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !isRaidActive && !isSelectingCard)
        {
            if (currentRaidIndex < raids.Length)
            {
                StartNextRaid();
            }
        }
    }

    private void StartNextRaid()
    {
        isRaidActive = true;
        isSelectingCard = false; // Снимаем блокировку

        RaidComposition currentRaid = raids[currentRaidIndex];
        Debug.Log($"<color=orange>Начинается этап: {currentRaid.raidName}</color>");

        SpawnGroup(tankPrefab, currentRaid.tanksCount);
        SpawnGroup(healerPrefab, currentRaid.healersCount);
        SpawnGroup(meleeDDPrefab, currentRaid.meleeDDCount);
        SpawnGroup(rangedDDPrefab, currentRaid.rangedDDCount);

        currentRaidIndex++;
    }

    private void SpawnGroup(GameObject prefab, int count)
    {
        if (prefab == null) return;

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * 3f;
            Vector3 pos = spawnPoint.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            GameObject enemy = Instantiate(prefab, pos, Quaternion.identity);

            // WaveManager считает только "своих" врагов
            if (enemy.TryGetComponent<Health>(out Health hp))
            {
                aliveEnemiesCount++;
                hp.OnDeath += HandleRaidEnemyDeath;
            }
        }
    }

    private void HandleRaidEnemyDeath()
    {
        aliveEnemiesCount--;

        // Если рейд активен и врагов не осталось — этап пройден
        if (isRaidActive && aliveEnemiesCount <= 0)
        {
            EndCurrentRaid();
        }
    }

    private void EndCurrentRaid()
    {
        isRaidActive = false;
        Debug.Log($"<color=yellow>Рейд {currentRaidIndex} зачищен!</color>");

        // 1. Исцеление Босса
        Health bossHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        if (bossHealth != null)
        {
            bossHealth.HealToMax();
            Debug.Log("<color=green>Дракон полностью исцелён!</color>");
        }

        // 2. Логика перехода и выбора карт
        if (currentRaidIndex < raids.Length)
        {
            isSelectingCard = true; // Блокируем пробел

            // Вызываем UI выбора карт
            CardSelectionManager.Instance.ShowCards();

            // Подписываемся на событие выбора карты, чтобы запустить следующий рейд
            CardSelectionManager.Instance.OnCardSelected += OnCardChosen;
        }
        else
        {
            Debug.Log("<color=green>Все 3 рейда зачищены! Здесь будет экран ПОБЕДЫ (BD-10).</color>");
        }
    }

    private void OnCardChosen(UpgradeCard card)
    {
        // Обязательно отписываемся, чтобы избежать случайных двойных срабатываний в будущем
        CardSelectionManager.Instance.OnCardSelected -= OnCardChosen;

        // Как только карта выбрана и UI закрыт, автоматически стартуем следующую волну
        StartNextRaid();
    }
}