using UnityEngine;

public class IceShield : MonoBehaviour
{
    [SerializeField] private float lifeTime = 10f;

    private Transform target;
    private PlayerHealthBar playerHealth;


    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        playerHealth = target.GetComponent<PlayerHealthBar>();
        if (playerHealth != null)
            playerHealth.isInvulnerable = true;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.isInvulnerable = false;
    }
    void Update()
    {
        // Follow player's exact position and rotation
        if (target != null)
        {
            transform.position = target.position;
            transform.rotation = target.rotation;
        }
    }
}
