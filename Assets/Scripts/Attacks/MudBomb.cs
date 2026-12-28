using UnityEngine;

public class MudBomb : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 10f;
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
            damageable.TakeDamage(30);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }
}
