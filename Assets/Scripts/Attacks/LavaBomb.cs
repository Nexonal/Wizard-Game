using UnityEngine;

public class LavaBomb : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 10f;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private GameObject lavaPuddle;

    private bool hasExploded = false;

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        // spawn explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        // spawn lava puddle
        if (lavaPuddle != null)
        {
            Instantiate(lavaPuddle, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);

    }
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
            damageable.TakeDamage(50);
            Explode();
        }

    }
   
    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }
}
