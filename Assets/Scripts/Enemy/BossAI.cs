using System.Collections;
using UnityEngine;
public class BossAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float stopDistance = 5f;

    [Header("Health")]
    public float maxHealth = 5000f;
    private float currentHealth;

    [Header("Basic Attack")]
    public GameObject basicProjectilePrefab;
    public float basicFireRate = 0.8f; 
    public float basicProjectileSpeed = 6f;

    [Header("Super Attack Timers")]
    public float superAttackCooldown = 6f; 
    private bool isUsingSuperAttack = false;


    [Header("Attack Timers")]
    public float attackCooldown = 4f;
    private bool isAttacking = false;

    [Header("AOE Attack")]
    public float aoeRadius = 4f;
    public int aoeDamage = 20;
    public ParticleSystem aoeParticleEffect;

    [Header("Projectile Attack")]
    public GameObject projectilePrefab;
    public int projectileCount = 8;
    public float projectileSpeed = 5f;

    [Header("Heal Attack")]
    public float healAmount = 20f;



    void MoveToPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
    }
    IEnumerator BasicAttackLoop()
    {
        while (true)
        {
            yield return new WaitUntil(() => !isUsingSuperAttack && player != null);

            ShootAtPlayer();

            yield return new WaitForSeconds(basicFireRate);
        }
    }

    void ShootAtPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        float angleDeg = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject bullet = Instantiate(
            basicProjectilePrefab,
            transform.position + (Vector3)(direction * 0.5f),
            Quaternion.Euler(0f, 0f, angleDeg - 90f)
        );


    }


    IEnumerator SuperAttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(superAttackCooldown);

            isUsingSuperAttack = true;

            int randomAttack = Random.Range(0, 3);

            switch (randomAttack)
            {
                case 0:
                    yield return StartCoroutine(AOEAroundPlayer());
                    break;
                case 1:
                    yield return StartCoroutine(ShootProjectiles());
                    break;
                case 2:
                    yield return StartCoroutine(HealSelf());
                    break;
            }

            isUsingSuperAttack = false;
        }
    }
    IEnumerator AOEAroundPlayer()
    {
        Debug.Log("Boss used AOE Attack!");
        if (aoeParticleEffect != null)
        {
            ParticleSystem effect = Instantiate(
                aoeParticleEffect,
                transform.position,
                Quaternion.identity
            );

            effect.Play();

            // Auto destroy after particle finishes
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }

        yield return new WaitForSeconds(1f);


        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(
            transform.position,
            aoeRadius
        );

        foreach (Collider2D hit in hitPlayers)
        {
            PlayerHealthBar playerHealth = hit.GetComponent<PlayerHealthBar>();
            if (hit.CompareTag("Player"))
            {
                Debug.Log("Player hit by AOE!");
                playerHealth.TakeDamage(20);


            }
        }
    }



    IEnumerator ShootProjectiles()
    {
        Debug.Log("Boss used Projectile Attack!");

        float angleStep = 360f / projectileCount;

        for (int i = 0; i < projectileCount; i++)
        {
            float angleDeg = i * angleStep; 
            float angleRad = angleDeg * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angleDeg),
                Mathf.Sin(angleDeg)
            ).normalized; // normalize to be safe

            GameObject bullet = Instantiate(
                projectilePrefab,
                transform.position + (Vector3)(direction * 0.5f), // offset so it doesn't spawn inside boss
                Quaternion.Euler(0f, 0f, angleDeg - 90f)
            );

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = direction * projectileSpeed;
            }
        }

        yield return null;
    }

    IEnumerator HealSelf()
    {
        Debug.Log("Boss healed!");

        yield return new WaitForSeconds(1f);

        currentHealth += healAmount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        Debug.Log("Boss HP: " + currentHealth);

        GetComponent<Damageable>().Heal(healAmount);
    }

    // Draw AOE radius in Scene View
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        if (player != null)
        {
            Gizmos.DrawWireSphere(transform.position, aoeRadius);
        }
    }


IEnumerator ChooseAttack()
    {
        isAttacking = true;

        int randomAttack = Random.Range(0, 3);

        switch (randomAttack)
        {
            case 0:
                yield return StartCoroutine(AOEAroundPlayer());
                break;

            case 1:
                yield return StartCoroutine(ShootProjectiles());
                break;

            case 2:
                yield return StartCoroutine(HealSelf());
                break;
        }

        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player").transform;

        StartCoroutine(BasicAttackLoop());
        StartCoroutine(SuperAttackLoop());
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;

        MoveToPlayer();

        if (!isAttacking)
        {
            StartCoroutine(ChooseAttack());
        }
    }
}
