using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SigilsInventoryUI : MonoBehaviour
{
    [SerializeField] private SigilsInventory inventory;

    [SerializeField] private TextMeshProUGUI fireText;
    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI earthText;

    public void UpdateUI()
    {
        fireText.text = inventory.fire.ToString();
        waterText.text = inventory.water.ToString();
        earthText.text = inventory.earth.ToString();
    }

}
