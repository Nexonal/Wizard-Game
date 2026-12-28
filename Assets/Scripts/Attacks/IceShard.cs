using UnityEngine;

public class IceShard : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealthBar playerHealth =
                collision.GetComponent<PlayerHealthBar>();

            if (playerHealth != null)
            {
                Destroy(this.gameObject);
                playerHealth.TakeDamage(20);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }
}
