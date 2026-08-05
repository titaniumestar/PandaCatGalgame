using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUIController : MonoBehaviour
{
    public GameObject[] languageButtonArray;
    public string currentLanguage = "English";

    public GameObject volumeSlider;
    public GameObject[] mainMenuMusicButtonArray;

    public LanguageSystem languageSystem;

    public BackgroundMusicSystem backgroundMusicSystem;

    public void SetImageColor(GameObject gameObject, Color color)
    {
        gameObject.GetComponent<Image>().color = color;
    }

    public void SetListImageColor(GameObject[] gameObjects, Color color)
    {
        for (int i = 0; i < gameObjects.Length; i++)
        {
            GameObject gameObject = gameObjects[i];
            SetImageColor(gameObject, color);
        }
    }

    public void BindSlider(GameObject slider, Action<float> onValueChanged, Text text, string format)
    {
        slider.GetComponent<Slider>().onValueChanged.AddListener((float value) =>
        {
            onValueChanged(value);
            text.text = value.ToString(format);
        });
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (languageSystem == null) languageSystem = FindAnyObjectByType<LanguageSystem>();
        if (backgroundMusicSystem == null) backgroundMusicSystem = FindAnyObjectByType<BackgroundMusicSystem>();

        foreach (GameObject languageButton in languageButtonArray)
        {
            GameObject captured = languageButton;
            captured.GetComponent<Button>().onClick.AddListener(() =>
            {
                SetListImageColor(languageButtonArray, new Color32(255, 255, 255, 255));
                SetImageColor(captured, Color.green);
                currentLanguage = captured.name;
                languageSystem.NewLanguageUpdate(currentLanguage);
            });
        }

        volumeSlider.GetComponent<Slider>().value = backgroundMusicSystem.gameObject.GetComponent<AudioSource>().volume;
        volumeSlider.transform.Find("Value").Find("Text").GetComponent<Text>().text = backgroundMusicSystem.gameObject.GetComponent<AudioSource>().volume.ToString("F2");

        BindSlider(volumeSlider, v => backgroundMusicSystem.gameObject.GetComponent<AudioSource>().volume = v, volumeSlider.transform.Find("Value").Find("Text").GetComponent<Text>(), "F2");

        foreach (GameObject mainMenuMusicButton in mainMenuMusicButtonArray)
        {
            GameObject captured = mainMenuMusicButton;
            captured.GetComponent<Button>().onClick.AddListener(() =>
            {
                SetListImageColor(mainMenuMusicButtonArray, new Color32(255, 255, 255, 255));
                SetImageColor(captured, Color.green);
                backgroundMusicSystem.SwitchAndPlayMusic(backgroundMusicSystem.TryGetAudioClip("mainMenu_" + captured.name));
                backgroundMusicSystem.mainMenuMusic = "mainMenu_" + captured.name;
            });
        }
    }
}