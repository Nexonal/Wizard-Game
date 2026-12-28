using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private float speed = 3f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        Vector2 direction =
            (player.transform.position - transform.position).normalized;

        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealthBar health = collision.GetComponent<PlayerHealthBar>();

            if (health != null)
            {
                health.TakeDamage(20);
            }
        }
    }

}