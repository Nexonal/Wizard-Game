using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
public class ElementalSurge : MonoBehaviour
{
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    [SerializeField] private float radius = 5f;
    [SerializeField] private float force = 20f;

    private Camera mainCam;
    private Vector3 camStartPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam = Camera.main;
        if (mainCam != null)
        {
            camStartPos = mainCam.transform.position;
            StartCoroutine(CameraShake());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator CameraShake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Player_MovementControl movement = null;
        if (player != null)
        {
            movement = player.GetComponent<Player_MovementControl>();
            if (movement != null)
                movement.canMove = false;
        }



        float timer = 0f;

        while (timer < shakeDuration)
        {
            float offsetX = Random.Range(-1f, 1f) * shakeMagnitude;
            float offsetY = Random.Range(-1f, 1f) * shakeMagnitude;

            // Keep original Z position
            mainCam.transform.position = new Vector3(
                camStartPos.x + offsetX,
                camStartPos.y + offsetY,
                camStartPos.z
            );

            timer += Time.deltaTime;

            yield return null;
        }

        // Reset camera position
        mainCam.transform.position = camStartPos;
        mainCam.transform.position = camStartPos;


        // UNFREEZE PLAYER
        if (movement != null)
            movement.canMove = true;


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

   
}
