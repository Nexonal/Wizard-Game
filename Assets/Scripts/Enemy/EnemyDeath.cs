using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    private SpawnerController spawner;
    private bool isDead;
    private WaveUI waveUI;
    private void Start()
    {
        waveUI = FindAnyObjectByType<WaveUI>();
    }
    public void Init(SpawnerController spawnerRef)
    {
        spawner = spawnerRef;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        spawner?.EnemyDied();
        Destroy(gameObject);

        if (waveUI != null)
        {
            waveUI.AddScore(10);
        }
    }

}
