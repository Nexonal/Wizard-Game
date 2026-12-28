using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SigilCasting : MonoBehaviour
{
    [SerializeField] private SpellController spellController;
    [SerializeField] private SigilsInventory inventory;
    [SerializeField] private SigilUI sigilUI;
    [SerializeField] private SigilsInventoryUI inventoryUI;
    [SerializeField] private PauseMenu pauseMenu;
    List<Sigils> currentSequence = new List<Sigils>();
    public static bool IsPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryUI.UpdateUI();
    }
    int CountInQueue(Sigils sigils)
    {
        int count = 0;

        foreach (var s in currentSequence)
        {
            if (s == sigils)
                count++;
        }

        return count;
    }

    void CastSpell()
    {

        int fireCount = 0;
        int waterCount = 0;
        int earthCount = 0;

        // Count sigils
        foreach (Sigils sigil in currentSequence)
        {
            if (sigil == Sigils.Fire)
            {
                fireCount++;
            }

            else if (sigil == Sigils.Water)
            {
                waterCount++;
            }

            else if (sigil == Sigils.Earth)
            {
                earthCount++;
            }
        }
        foreach (Sigils sigil in currentSequence)
        {
            inventory.Consume(sigil);
        }

        inventoryUI.UpdateUI();
        // SPELL CHECKS

        if (fireCount == 3)
        {
            Debug.Log("Cast Fire Blast!");
            spellController.CastFireBlast();
            
        }

        else if (waterCount == 3)
        {
            Debug.Log("Cast Water Bullets!");
            spellController.CastWaterBullet();
        }

        else if (earthCount == 3)
        {
            Debug.Log("Cast Earth Quake!");
            spellController.CastEarthQuake();
        }



        else if (waterCount == 1 && fireCount == 2)
        {
            Debug.Log("Cast Steam Cloud!");
            spellController.CastSteamCloud();

        }

        else if (waterCount == 1 && earthCount == 2)
        {
            Debug.Log("Cast Mud bombs!");
            spellController.CastMudBomb();
        }


        else if (fireCount == 1 && waterCount == 2)
        {
            Debug.Log("Cast Tornado!");
            spellController.CastTornado();
        }
        else if (fireCount == 1 && earthCount == 2)
        {
            Debug.Log("Cast Meteor strike!");
            spellController.CastMeteorStrike();

        }


        else if (earthCount == 1 && waterCount == 2)
        {
            Debug.Log("Cast Ice Shield!");
            spellController.CastIceShield();

        }
        else if (earthCount == 1 && fireCount == 2)
        {
            Debug.Log("Cast Lava bomb!");
            spellController.CastLavaBomb();
        }


        else if(fireCount == 1 && earthCount == 1 && waterCount == 1)
        {
            Debug.Log("Cast Elemental surge!");
            spellController.CastElementalSurge();
        }



    }


    // Update is called once per frame
    void Update()
    {
        if (pauseMenu.isPaused)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            spellController.CastBasicAttack();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (inventory.fire - CountInQueue(Sigils.Fire) <= 0) return;

            currentSequence.Add(Sigils.Fire);
            sigilUI.UpdateSigils(currentSequence);
            Debug.Log("Added Fire");
        }


        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (inventory.water - CountInQueue(Sigils.Water) <= 0) return;

            currentSequence.Add(Sigils.Water);
            sigilUI.UpdateSigils(currentSequence);
            Debug.Log("Added Water");

        }


        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (inventory.earth - CountInQueue(Sigils.Earth) <= 0) return;

            currentSequence.Add(Sigils.Earth);
            sigilUI.UpdateSigils(currentSequence);
            Debug.Log("Added Earth");
        }

        if (currentSequence.Count == 3)
        {
            CastSpell();

            currentSequence.Clear(); // Reset after spell cast
            sigilUI.UpdateSigils(currentSequence);

        }


    }
}
