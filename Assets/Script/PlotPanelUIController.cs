using UnityEngine;
using UnityEngine.UI;

public class PlotPanelUIController : MonoBehaviour
{
    public string currentPlot;
    public string[] nextPlot = new string[4];
    public Image sceneImage;
    public Animator animator;
    public Image dialogImage;
    public Text dialogName;
    public Text discourse;
    public Text[] choices = new Text[4];

    public string currentLanguage = "English";

    public PlotSystem plotSystem;
    public LanguageSystem languageSystem;

    void LanguageUpdate(string newLanguage)
    {
        currentLanguage = newLanguage;
    }

    void LanguageLabelUpdate(GameObject languageLabel,string newLabel, string language)
    {
        languageLabel.GetComponent<LanguageLabel>().labelKey = newLabel;
        languageLabel.GetComponent<LanguageLabel>().ChangeLabel(language);
    }

    void ChoicesUpdate(Text[] choices)
    {
        for (int i = 0; i < nextPlot.Length && i < choices.Length; i++) if (nextPlot[i] == "") choices[i].transform.GetComponent<Button>().enabled = false;
    }

    void ChangePlotPanel(Text newChoice)
    {
        string newPlot = "";

        for (int i = 0; i < choices.Length; i++) if (newChoice == choices[i])
        {
            newPlot = nextPlot[i];
            break;
        }

        if (newPlot == "" || currentPlot == newPlot) return;

        currentPlot = newPlot;

        TextAsset[] plotFileTable = PlotSystem.plotFile;
        PlotData plotFile = new PlotData();

        foreach (var file in plotFileTable) if (currentPlot == file.name)
        {
            plotFile = JsonUtility.FromJson<PlotData>(file.text);
            break;
        }

        if (plotFile.Character == null) return;

        LanguageLabelUpdate(discourse.gameObject, plotFile.Discourse, currentLanguage);

        for (int i = 0; i < choices.Length; i++)
        {
            LanguageLabelUpdate(choices[i].gameObject, "", currentLanguage);
            nextPlot[i] = "";
        }

        for (int i = 0; i < plotFile.Choices.Length; i++)
        {
            LanguageLabelUpdate(choices[i].gameObject, plotFile.Choices[i].Label, currentLanguage);
            nextPlot[i] = plotFile.Choices[i].NextPlot;
        }

        ChoicesUpdate(choices);

        TextAsset[] characterFileTable = PlotSystem.characterFile;
        CharacterData characterFile = new CharacterData();

        foreach (var file in characterFileTable) if (plotFile.Character == file.name)
        {
            characterFile = JsonUtility.FromJson<CharacterData>(file.text);
            break;
        }

        States characterStates = new States();

        foreach (States states in characterFile.States) if (plotFile.State == states.State)
        {
            LanguageLabelUpdate(dialogName.gameObject, states.Name, currentLanguage);
            characterStates = states;
            break;
        }

        Sprite[] characterSpriteFileTable = PlotSystem.characterSpriteFile;

        foreach (Sprite sprite in characterSpriteFileTable) if (characterStates.SceneSprite == sprite.name)
        {
            sceneImage.sprite = sprite;
            if (characterStates.State == "Unknow") sceneImage.color = Color.black;
            else sceneImage.color = Color.white;
            break;
        }

        foreach (Sprite sprite in characterSpriteFileTable) if (characterStates.DialogSprite == sprite.name)
        {
            dialogImage.sprite = sprite;
            if (characterStates.State == "Unknow") dialogImage.color = Color.black;
            else dialogImage.color = Color.white;
            break;
        }
        
        animator.Play(plotFile.AnimationClip);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (plotSystem == null) plotSystem = FindAnyObjectByType<PlotSystem>();
        if (languageSystem == null) languageSystem = FindAnyObjectByType<LanguageSystem>();

        languageSystem.LanguageUpdate();

        Transform plotPanel = transform.parent;

        sceneImage = plotPanel.Find("SceneImage").GetComponent<Image>();
        animator = plotPanel.Find("SceneImage").GetComponent<Animator>();

        Transform dialogPanel = plotPanel.Find("DialogPanel");

        dialogImage = dialogPanel.Find("DialogImage").GetComponent<Image>();
        dialogName = dialogPanel.Find("Name").GetComponent<Text>();
        discourse = dialogPanel.Find("Discourse").GetComponent<Text>();

        for (int i = 0; i < choices.Length; i++) choices[i] = dialogPanel.Find("Choice_" + i.ToString()).GetComponent<Text>();

        nextPlot[0] = "0";

        ChoicesUpdate(choices);

        foreach (Text choice in choices)
        {
            Text captured = choice;
            captured.GetComponent<Button>().onClick.AddListener(() => ChangePlotPanel(captured));
        }
    }

    void OnEnable()
    {
        LanguageSystem.LanguageChanged += LanguageUpdate;
    }

    void OnDisable()
    {
        LanguageSystem.LanguageChanged -= LanguageUpdate;
    }
}