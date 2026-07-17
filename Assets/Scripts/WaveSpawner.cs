using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Tooltip("Время между волнами в секундах")]
    [SerializeField] private float timeBetweenWaves = 5f;

    [Tooltip("Сколько врагов появится в первой волне")]
    [SerializeField] private int enemiesInFirstWave = 3;

    [Tooltip("На сколько врагов будет увеличиваться каждая следующая волна")]
    [SerializeField] private int enemyIncreasePerWave = 2;

    private int currentWave = 0;
    private int currentEnemiesToSpawn;

    private void Start()
    {
        currentEnemiesToSpawn = enemiesInFirstWave;

        if (spawnPoints.Length == 0)
        {
            Debug.LogError("ВНИМАНИЕ: Точки спавна не назначены!");
            return;
        }

        // Запускаем бесконечный цикл волн
        StartCoroutine(SpawnWavesRoutine());
    }

    private IEnumerator SpawnWavesRoutine()
    {
        // Бесконечный цикл, пока игра не закончится (или босс не умрет)
        while (true)
        {
            currentWave++;
            Debug.Log($"<color=cyan>--- ВОЛНА {currentWave} НАЧАЛАСЬ ---</color>");

            // Спавним нужное количество врагов
            for (int i = 0; i < currentEnemiesToSpawn; i++)
            {
                SpawnSingleEnemy();

                // Небольшая пауза между спавном каждого врага, чтобы они не появлялись в одной точке одновременно
                yield return new WaitForSeconds(0.5f);
            }

            // Увеличиваем сложность для следующей волны
            currentEnemiesToSpawn += enemyIncreasePerWave;

            Debug.Log($"<color=yellow>Ожидание {timeBetweenWaves} сек. до следующей волны...</color>");

            // Ждем заданное время до старта следующей волны
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private void SpawnSingleEnemy()
    {
        // Выбираем случайную точку спавна из нашего массива
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        // Создаем врага
        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}