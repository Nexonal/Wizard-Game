using UnityEngine;
using System.Collections;
public class BreakableBlock : MonoBehaviour
{
    [SerializeField] private GameObject smallerBlockPrefab;

    [SerializeField] private int piecesToSpawn = 4;
    [SerializeField] private float explosionForce = 5f;

    [SerializeField] private int generation = 0;
    [SerializeField] private int maxGeneration = 2;
    private bool isBroken = false;
    void Break()
    {
        if (isBroken) return;
        isBroken = true;

        if (generation >= maxGeneration)
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < piecesToSpawn; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * 0.3f;

            // Instantiate a copy of THIS object
            GameObject piece = Instantiate(
                gameObject,
                (Vector2)transform.position + randomOffset,
                Quaternion.identity
            );

            piece.transform.localScale = transform.localScale * 0.5f;

            BreakableBlock block = piece.GetComponent<BreakableBlock>();
            block.generation = generation + 1;
            block.maxGeneration = maxGeneration;
            block.isBroken = false; // ← Reset the flag on the new copy

            Collider2D col = piece.GetComponent<Collider2D>();
            if (col != null)
                block.StartCoroutine(block.EnableColliderAfterDelay(col, 0.1f));

            Rigidbody2D rb = piece.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                rb.AddForce(randomDirection * explosionForce, ForceMode2D.Impulse);
            }
        }

        Destroy(gameObject);
    }
    IEnumerator EnableColliderAfterDelay(Collider2D col, float delay)
    {
        col.enabled = false;
        yield return new WaitForSeconds(delay);
        col.enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Ignore collisions with other rocks
        if (collision.gameObject.CompareTag("Rocks")) return;
        if (collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.CompareTag("Enemy")) return;

        if (collision.gameObject.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
        }

        Break();
    }

}
