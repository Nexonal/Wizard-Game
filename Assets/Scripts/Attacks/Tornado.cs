using UnityEngine;

public class Tornado : MonoBehaviour
{


    [SerializeField] private float pullForce = 10f;



    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 direction = ((Vector2)transform.position - rb.position).normalized;
                rb.linearVelocity += direction * pullForce * Time.deltaTime;
            }

            Damageable damageable = collision.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(1);
            }


        }
    }



}
