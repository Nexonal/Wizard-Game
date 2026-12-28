using UnityEngine;

public class SigilsInventory : MonoBehaviour
{
    public int fire = 3;
    public int water = 3;
    public int earth = 3;

    [Header("UI")]
    public SigilsInventoryUI ui;
    public bool HasSigil(Sigils sigils)
    {
        return sigils switch
        {
            Sigils.Fire => fire > 0,
            Sigils.Water => water > 0,
            Sigils.Earth => earth > 0,
            _ => false
        };
    }

    public void Consume(Sigils type)
    {
        switch (type)
        {
            case Sigils.Fire: fire--; break;
            case Sigils.Water: water--; break;
            case Sigils.Earth: earth--; break;
        }
        ui.UpdateUI();
    }
    public void AddSigil(Sigils type)
    {
        switch (type)
        {
            case Sigils.Fire: fire++; break;
            case Sigils.Water: water++; break;
            case Sigils.Earth: earth++; break;
        }
        ui.UpdateUI();
    }


}
