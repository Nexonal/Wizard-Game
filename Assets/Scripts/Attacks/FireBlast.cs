using UnityEngine;

public class FireBlast : MonoBehaviour
{
    [SerializeField] private float extendSpeed = 6f;
    [SerializeField] private float maxLength = 1f;
    [SerializeField] private float lifeTime = 1f;
    [SerializeField] private float distanceInFront = 10f;

    private Vector3 initialScale;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Damageable damageable = collision.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(1);
            }
        }
    }

    void Start()
    {
        initialScale = new Vector3(1f, 0.1f, 1f);
        transform.localScale = initialScale;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Follow player facing
        if (target != null)
        {
            Vector3 spawnPosition =
                target.position + target.up * distanceInFront;

            transform.position = spawnPosition;
            transform.rotation = target.rotation;
        }

        // Extend blast
        if (transform.localScale.y < maxLength)
        {
            transform.localScale +=
                new Vector3(0f, extendSpeed * Time.deltaTime, 0f);

            // Push forward while extending
            transform.position +=
                transform.up * (extendSpeed * 0.5f) * Time.deltaTime;
        }
    }
}