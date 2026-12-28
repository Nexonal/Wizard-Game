using UnityEngine;

public class WaterBullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float rotateSpeed =50f;
    [SerializeField] private float lifeTime = 3f;

    private Transform target;

    void Start()
    {
        Destroy(gameObject, lifeTime);

        // Find closest enemy
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = enemy.transform;
            }
        }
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

    void Update()
    {
        // If target exists
        if (target != null)
        {
            Vector2 direction = (Vector2)target.position - (Vector2)transform.position;
            direction.Normalize();

            // Rotate towards enemy
            float rotateAmount = Vector3.Cross(direction, transform.up).z;

            transform.Rotate(0, 0, -rotateAmount * rotateSpeed * Time.deltaTime);
        }

        // Move forward
        transform.position += transform.up * speed * Time.deltaTime;
    }

}