using UnityEngine;

public class BasicAttack : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 30f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable;
        Debug.Log("Collided with: " + collision.gameObject.name);
        if (collision.TryGetComponent<Damageable>(out damageable))
        {

            Destroy(this.gameObject); // Destroy the bullet
            damageable.TakeDamage(10);
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name);

        if (collision.gameObject.GetComponent<BreakableBlock>() != null)
        {
            Destroy(gameObject);
        }


    }


    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }
}
