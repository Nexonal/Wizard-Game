using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] private UIsliderUpdater sliderUI;
    public bool isInvulnerable = false;
    private float currenthealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currenthealth = maxHealth;
        sliderUI.SetSliderValue(currenthealth);
    }

    void Die()
    {
        Debug.Log("Player Died!");


        SceneManager.LoadScene("Lose");

    }
    public void TakeDamage(float damage)
    {
        if (isInvulnerable) return;
        currenthealth -= damage;

        // prevent negative health
        currenthealth = Mathf.Max(currenthealth, 0);

        Debug.Log("Player Health: " + currenthealth);
        sliderUI.SetSliderValue(currenthealth);

        if (currenthealth <= 0)
        {
            Die();
        }

    }
    public void Heal(float amount)
    {
        currenthealth += amount;

        // prevent health going above max
        currenthealth = Mathf.Min(currenthealth, maxHealth);

        Debug.Log("Player Health: " + currenthealth);

        sliderUI.SetSliderValue(currenthealth);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
