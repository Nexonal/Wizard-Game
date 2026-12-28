using UnityEngine;


public class WizardAi : MonoBehaviour
{

    [Header("Movement")]
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stopDistance = 5f;

    [Header("Attack")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float attackCooldown = 0.3f;


    private float nextAttackTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Shoot()
    {
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        Vector2 direction = (player.position - shootPoint.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        Quaternion rot = Quaternion.Euler(0, 0, angle);

        Instantiate(projectile, shootPoint.position, rot);
    }


    void MoveTowardsPlayer()
    {
        Vector2 direction =
            (player.position - transform.position).normalized;

        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);


        if (distance > stopDistance)
        {
            MoveTowardsPlayer();
        }
        else
        {
 
            Shoot();
        }
    }
}
