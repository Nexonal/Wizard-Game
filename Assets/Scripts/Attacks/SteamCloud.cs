using UnityEngine;

public class SteamCloud : MonoBehaviour
{
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float speed = 20f;
    [SerializeField] private float pushForce = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable;
        Debug.Log("Collided with: " + collision.gameObject.name);
        if (collision.TryGetComponent<Damageable>(out damageable) && (collision.CompareTag("Enemy")))
        {
            damageable.TakeDamage(1);
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // Push enemy in steam direction
                Vector2 pushDir = transform.up.normalized;

                rb.AddForce(pushDir * pushForce, ForceMode2D.Impulse);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }


}