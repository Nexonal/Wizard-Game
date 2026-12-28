using System;
using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour
{
    [SerializeField] private UIsliderUpdater sliderUI;
    [Header("Mana Settings")]
    [SerializeField] private float maxMana = 250f;
    [SerializeField] private float currentMana = 250f;

    [Header("Regen Settings")]
    [SerializeField] private float regenRate = 5f; // mana per second
    public void ManaUse(float amount)
    {
        if (currentMana <= 0) return;

        currentMana -= amount;
        currentMana = Mathf.Max(currentMana, 0);

        UpdateUI();
    }
    void RegenMana()
    {
        if (currentMana >= maxMana) return;

        currentMana += regenRate * Time.deltaTime;
        currentMana = Mathf.Min(currentMana, maxMana);

        UpdateUI();
    }

    public bool CanUseMana(float amount)
    {
        return currentMana >= amount;
    }

    private void UpdateUI()
    {
        sliderUI.SetSliderValue(currentMana);
    }


    void Start()
    {
        currentMana = maxMana;
        UpdateUI();
    }
    void Update()
    {
        RegenMana();
    }
}
