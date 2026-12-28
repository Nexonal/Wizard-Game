using System.Collections;
using UnityEngine;

public class ExplosionForce : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float force = 20f;

    private void Start()
    {
        StartCoroutine(Explode());
    }

    IEnumerator Explode()
    {
        yield return new WaitForFixedUpdate();

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Debug.Log("Triggered");

                Vector2 direction =
                    (rb.position - (Vector2)transform.position);

                if (direction == Vector2.zero)
                    direction = Vector2.up;

                direction.Normalize();

                float distance =
                    Vector2.Distance(transform.position, rb.position);

                float strength =
                    Mathf.Clamp01(1 - (distance / radius));

                rb.AddForce(direction * force * strength,
                    ForceMode2D.Impulse);
                Damageable damageable = hit.GetComponent<Damageable>();

                if (damageable != null)
                {
                    damageable.TakeDamage(100);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}