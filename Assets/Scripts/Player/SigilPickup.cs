using UnityEngine;

public class SigilPickup : MonoBehaviour
{
    public Sigils sigilType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        SigilsInventory inventory = other.GetComponent<SigilsInventory>();

        if (inventory != null)
        {
            inventory.AddSigil(sigilType);
            Debug.Log("Picked up: " + sigilType);
        }

        Destroy(gameObject);
    }
}