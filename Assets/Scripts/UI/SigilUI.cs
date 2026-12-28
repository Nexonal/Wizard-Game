using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SigilUI : MonoBehaviour
{
    [SerializeField] private Image[] SigilSlot;

    [Header("Sigil Sprites")]
    [SerializeField] private Sprite fireSprite;
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite earthSprite;

    public void UpdateSigils(List<Sigils> sigils)
    {
        // STEP 1: Clear all slots first
        for (int i = 0; i < SigilSlot.Length; i++)
        {
            SigilSlot[i].enabled = false;
            SigilSlot[i].sprite = null;
        }

        // STEP 2: Fill with current sigils
        for (int i = 0; i < sigils.Count && i < SigilSlot.Length; i++)
        {
            SigilSlot[i].enabled = true;

            switch (sigils[i])
            {
                case Sigils.Fire:
                    SigilSlot[i].sprite = fireSprite;
                    break;

                case Sigils.Water:
                    SigilSlot[i].sprite = waterSprite;
                    break;

                case Sigils.Earth:
                    SigilSlot[i].sprite = earthSprite;
                    break;
            }
        }
    }
}