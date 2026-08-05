using UnityEngine;

[System.Serializable]
public class Choices
{
    public int Choice;
    public string Label;
    public string NextPlot;
}

[System.Serializable]
public class PlotData
{
    public string Character;
    public string State;
    public string AnimationClip;
    public string Discourse;
    public Choices[] Choices;
}

[System.Serializable]
public class States
{
    public string State;
    public string Name;
    public string SceneSprite;
    public string DialogSprite;
}

[System.Serializable]
public class CharacterData
{
    public States[] States;
}

public class PlotSystem : MonoBehaviour
{
    public static TextAsset[] plotFile;
    public static TextAsset[] characterFile;
    public static Sprite[] characterSpriteFile;

    public static string currentPlot = "0";

    void Awake()
    {
        plotFile = Resources.LoadAll<TextAsset>("Plots");
        characterFile = Resources.LoadAll<TextAsset>("Characters");
        characterSpriteFile = Resources.LoadAll<Sprite>("CharacterSprites");
    }
}