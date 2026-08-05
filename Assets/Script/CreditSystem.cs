using UnityEngine;

[System.Serializable]
public class CreditList
{
    public string Name;
    public string Username;
}

[System.Serializable]
public class CreditType
{
    public string TypeName;
    public CreditList[] CreditList;
}

[System.Serializable]
public class CreditData
{
    public CreditType[] CreditType;
}

public class CreditSystem : MonoBehaviour
{
    public static CreditData creditData;
    public Sprite creditUIBackground;

    void Awake()
    {
        creditData = JsonUtility.FromJson<CreditData>(Resources.Load<TextAsset>("CreditsData").text);
    }
}