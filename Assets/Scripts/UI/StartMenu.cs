using UnityEngine;
using UnityEngine.SceneManagement;
public class StartMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject howToPlayUI;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        howToPlayUI.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        howToPlayUI.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
