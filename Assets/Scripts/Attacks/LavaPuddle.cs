using UnityEngine;

public class LavaPuddle : MonoBehaviour
{

    [Header("Damage Settings")]

    [SerializeField] private float tickRate = 0.1f;

    [Header("Lifetime")]
    [SerializeField] private float lifeTime = 6f;

    private float nextDamageTime = 0f;
    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;

        if (Time.time < nextDamageTime) return;

        Damageable damageable = collision.GetComponent<Damageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(10);
            nextDamageTime = Time.time + tickRate;
        }
    }
}



