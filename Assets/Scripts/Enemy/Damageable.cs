using System;
using UnityEngine;
using UnityEngine.UI;

public class Damageable : MonoBehaviour
{
    [SerializeField] private GameObject fireSigilPrefab;
    [SerializeField] private GameObject waterSigilPrefab;
    [SerializeField] private GameObject earthSigilPrefab;



    void SpawnRandomSigil()
    {
        int random = UnityEngine.Random.Range(0, 3);

        GameObject prefabToSpawn = null;

        switch (random)
        {
            case 0:
                prefabToSpawn = fireSigilPrefab;
                break;

            case 1:
                prefabToSpawn = waterSigilPrefab;
                break;

            case 2:
                prefabToSpawn = earthSigilPrefab;
                break;
        }

        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 0.5f;

        Instantiate(
            prefabToSpawn,
            transform.position + (Vector3)randomOffset,
            Quaternion.identity
        );
    }
    void Die()
    {
        GetComponent<EnemyDeath>()?.Die();
        SpawnRandomSigil();
    }
    [SerializeField] private AudioClip sfxDamage;
    [SerializeField] private UIsliderUpdater sliderUI;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;


    void Start()
    {
        currentHealth = maxHealth;

        sliderUI.SetSliderValue(currentHealth);

    }
    public void TakeDamage(int Amount)
    {
        //AudioSource hitsfx = Instantiate(sfxDamage);
        //Destroy(hitsfx.gameObject, hitsfx.clip.length);

        var hitSfx = GameObject.Find("SoundEffectPlayer");
        if (hitSfx && hitSfx.TryGetComponent<AudioSource>(out AudioSource source))
        {
            source.PlayOneShot(sfxDamage);
        }
        currentHealth -= Amount;
        sliderUI.SetSliderValue(currentHealth);
        if (currentHealth <= 0) 
        {

            Die();

        }


    }


    public void Heal(float amount)
    {
        currentHealth += amount;

        // prevent health going above max
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log("Player Health: " + currentHealth);

        sliderUI.SetSliderValue(currentHealth);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.CompareTag("Enemy")) return;


    }
} 
