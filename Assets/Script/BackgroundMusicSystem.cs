using UnityEngine;
using System.Collections.Generic;

public class BackgroundMusicSystem : MonoBehaviour
{
    private float CountDown;
    public string state;
    
    public string mainMenuMusic;

    private Dictionary<string, AudioClip> audioClip;
    public AudioSource audioSource;

    public AudioClip TryGetAudioClip(string key)
    {
        if (audioClip.TryGetValue(key, out AudioClip value)) return value;
        return null;
    }

    public void SwitchAndPlayMusic(AudioClip music)
    {
        audioSource.clip = music;
        audioSource.Play();
    }

    public void RandomPlayMusic(string prefix)
    {
        int randomIndex = Random.Range(0, audioClip.Count - 1);
        if (audioClip.TryGetValue(prefix + randomIndex, out AudioClip value)) SwitchAndPlayMusic(value);
    }

    void Awake()
    {
        audioClip = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in Resources.LoadAll<AudioClip>("BackgroundMusics"))
        {
            audioClip[clip.name] = clip;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = transform.GetComponent<AudioSource>();

        if (audioClip.TryGetValue(mainMenuMusic, out AudioClip value)) SwitchAndPlayMusic(value);
    }

    void Update()
    {
        if (audioSource.isPlaying == false)
        {
            if (CountDown > 0)
            {
                CountDown -= Time.deltaTime;
            }
            else
            {
                if (state == "mainMenu") if (audioClip.TryGetValue(mainMenuMusic, out AudioClip value)) SwitchAndPlayMusic(value);
                else if (state == "plot") RandomPlayMusic("music_");
                CountDown = 10;
            }
        }
    }
}