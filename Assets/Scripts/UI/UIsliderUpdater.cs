using UnityEngine;
using UnityEngine.UI;

public class UIsliderUpdater : MonoBehaviour
{
    [SerializeField] private Slider sliderUi;
    public void SetSliderValue(float value)
    {
        sliderUi.value = value;
    }

}
