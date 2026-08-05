using UnityEngine;
using UnityEngine.UI;

public class MainMenuUIController : MonoBehaviour
{
    public GameObject startButton;
    public GameObject settingsButton;
    public GameObject creditsButton;

    public GameObject plotPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    private BackgroundMusicSystem backgroundMusicSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (backgroundMusicSystem == null) backgroundMusicSystem = FindAnyObjectByType<BackgroundMusicSystem>();

        startButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            GameObject panel = Instantiate(plotPanel, transform.parent.parent);
            panel.name = plotPanel.name;

            backgroundMusicSystem.RandomPlayMusic("music_");
            backgroundMusicSystem.state = "plot";
            Destroy(transform.parent.gameObject);
        });

        settingsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            GameObject panel = Instantiate(settingsPanel, transform.parent);
            panel.name = settingsPanel.name;
        });

        creditsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            GameObject panel = Instantiate(creditsPanel, transform.parent);
            panel.name = creditsPanel.name;
        });
    }
}