using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
[System.Serializable]
public class WaveEnemy
{
    public GameObject prefab;
    public int count;
}

[System.Serializable]
public class Wave
{
    public WaveEnemy[] enemies;
}



// ─── SpawnerController ────────────────────────────────────────────────────────


public class SpawnerController : MonoBehaviour
{
    [Header("Waves")]
    [SerializeField] private List<Wave> waves = new List<Wave>();

    [Header("Spawn Area")]
    [SerializeField] private Vector2 spawnAreaMin;
    [SerializeField] private Vector2 spawnAreaMax;

    [Header("Timing")]
    [SerializeField] private float timeBetweenSpawns = 0.3f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI enemiesText;

    private int currentWaveIndex;
    private int enemiesAlive;
    private bool isSpawning;

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    public void EnemyDied()
    {
        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);
        UpdateUI();
    }
    void UpdateUI()
    {
        waveText.text = "Wave " + (currentWaveIndex + 1);
        enemiesText.text = "Enemies Left: " + enemiesAlive;
    }
    Vector3 GetRandomSpawnPosition()
    {
        return new Vector3(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y),
            0f
        );
    }

    IEnumerator RunWaves()
    {
        for (currentWaveIndex = 0; currentWaveIndex < waves.Count; currentWaveIndex++)
        {
            yield return StartCoroutine(RunWave(waves[currentWaveIndex]));

        }


        Debug.Log("All waves complete.");

        SceneManager.LoadScene("Win");

    }

    IEnumerator RunWave(Wave wave)
    {
        // Tally total before spawning so early deaths don't trigger completion
        enemiesAlive = 0;
        foreach (WaveEnemy enemyType in wave.enemies)
            enemiesAlive += enemyType.count;
        UpdateUI();
        // Spawn all enemies
        isSpawning = true;

        foreach (WaveEnemy enemyType in wave.enemies)
        {
            for (int i = 0; i < enemyType.count; i++)
            {
                SpawnEnemy(enemyType.prefab);
                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }
        isSpawning = false;
        Debug.Log($"Wave {currentWaveIndex + 1} done spawning — enemiesAlive: {enemiesAlive}");

        yield return new WaitUntil(() => !isSpawning && enemiesAlive <= 0);
        Debug.Log($"Wave {currentWaveIndex + 1} cleared");

    }

    void SpawnEnemy(GameObject prefab)
    {
        GameObject enemy = Instantiate(prefab, GetRandomSpawnPosition(), Quaternion.identity);

        EnemyDeath death = enemy.GetComponent<EnemyDeath>();
        if (death == null)
        {
            Debug.LogError($"Prefab '{prefab.name}' is missing an EnemyDeath component.", enemy);
            return;
        }

        death.Init(this);
    }
}