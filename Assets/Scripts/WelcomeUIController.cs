using UnityEngine;

public class WelcomeUIController : MonoBehaviour
{
    public GameObject welcomePanel;

    void Start()
    {
        welcomePanel.SetActive(true);
    }

    public void StartAR()
    {
        welcomePanel.SetActive(false);
    }
}
