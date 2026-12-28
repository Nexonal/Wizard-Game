
using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

public class EarthQuake : MonoBehaviour
{
    [SerializeField] private float expandSpeed = 3.0f;
    [SerializeField] private Vector3 targetScale = new Vector3(8, 8, 1);

    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    [SerializeField] private float lifeTime = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Camera mainCam;
    private Vector3 camStartPos;

    bool playerCanMove;

    void Start()
    {
        transform.localScale = Vector3.zero;
        mainCam = Camera.main;

        if (mainCam != null)
        {
            camStartPos = mainCam.transform.position;
            StartCoroutine(CameraShake());
        }

        Destroy(gameObject, lifeTime);

    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, expandSpeed*Time.deltaTime);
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
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Damageable damageable = collision.GetComponent<Damageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(30);
            }
        }
    }
}
