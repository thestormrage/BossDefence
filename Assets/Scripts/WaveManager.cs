using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // Нужно для перезагрузки сцены

public class WaveManager : MonoBehaviour
{
    [Header("Raid Composition")]
    [SerializeField] private GameObject tankPrefab;
    [SerializeField] private GameObject healerPrefab;
    [SerializeField] private GameObject ddPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;

    [Tooltip("Перетащите сюда капсулу Босса")]
    [SerializeField] private Health bossHealth;

    private int activeEnemies = 0;
    private bool isWaveActive = false;
    private bool isWaitingForStart = true;
    private int currentWaveNum = 1;

    private void Start()
    {
        // Подписываемся на событие смерти босса
        if (bossHealth != null)
        {
            bossHealth.OnDeath += HandleBossDeath;
        }
        else
        {
            Debug.LogError("ВНИМАНИЕ: Не назначен босс в WaveManager!");
        }

        Debug.Log($"<color=green>Готово к бою. Нажмите [ПРОБЕЛ] чтобы начать волну {currentWaveNum}.</color>");
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Ручной старт волны по пробелу
        //if (isWaitingForStart && Keyboard.current.spaceKey.wasPressedThisFrame)
        //{
        //    StartWave();
        //}
    }

    private void StartWave()
    {
        isWaitingForStart = false;
        isWaveActive = true;
        Debug.Log($"<color=cyan>--- ВОЛНА {currentWaveNum} НАЧАЛАСЬ ---</color>");

        // Спавн полного состава рейда:
        SpawnEnemy(tankPrefab);        // 1 Танк
        SpawnEnemy(healerPrefab);      // 1 Хил

        for (int i = 0; i < 3; i++)
        {
            SpawnEnemy(ddPrefab);      // 3 ДД
        }
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || spawnPoints.Length == 0) return;

        Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        GameObject enemyObj = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        // Получаем компонент Health заспавненного врага, чтобы отслеживать его смерть
        if (enemyObj.TryGetComponent<Health>(out Health enemyHealth))
        {
            activeEnemies++;

            // Создаем локальную функцию для подписки, чтобы потом корректно отписаться
            Action onDeathCallback = null;
            onDeathCallback = () =>
            {
                activeEnemies--;
                enemyHealth.OnDeath -= onDeathCallback; // Отписываемся во избежание утечек памяти
                CheckWaveState();
            };

            enemyHealth.OnDeath += onDeathCallback;
        }
    }

    private void CheckWaveState()
    {
        // Если бой идет, и живых врагов не осталось — волна пройдена
        if (isWaveActive && activeEnemies <= 0)
        {
            isWaveActive = false;
            isWaitingForStart = true; // Снова ждем пробел
            currentWaveNum++;
            Debug.Log($"<color=yellow>Рейд уничтожен! Нажмите [ПРОБЕЛ] для запуска волны {currentWaveNum}</color>");
        }
    }

    private void HandleBossDeath()
    {
        Debug.Log("<color=red>БОСС МЕРТВ! Перезапуск попытки...</color>");

        // Самый простой способ перезапустить всё с нуля для прототипа — просто перезагрузить текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}