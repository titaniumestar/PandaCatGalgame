using UnityEngine;
using UnityEngine.UI;

public class CreditsUIController : MonoBehaviour
{
    string currentLanguage = "English";

    public CreditSystem creditSystem;

    void LanguageUpdate(string newLanguage)
    {
        currentLanguage = newLanguage;
    }

    float HalfCreditPanelHigh (CreditList[] creditList)
    {
        float halfHigh = 2.5f + creditList.Length * 27.5f;
        return halfHigh;
    }

    void SpawnCreditUI()
    {
        Font creditFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        CreditType[] creditType = CreditSystem.creditData.CreditType;

        float positionY = 208;

        for (int index = 0; index < creditType.Length; index++)
        {
            Transform creditPanel = new GameObject(creditType[index].TypeName, typeof(Image)).transform;
            creditPanel.SetParent(transform.parent);

            creditPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, positionY);
            creditPanel.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 5 + creditType[index].CreditList.Length * 55);

            creditPanel.GetComponent<Image>().color = new Color32(0, 0, 0, 100);

            GameObject theme = new GameObject("Theme", typeof(Text), typeof(LanguageLabel));
            theme.transform.SetParent(creditPanel);

            theme.GetComponent<Text>().font = creditFont;
            theme.GetComponent<Text>().alignment = TextAnchor.UpperLeft;
            theme.GetComponent<Text>().resizeTextForBestFit = true;
            theme.GetComponent<Text>().resizeTextMaxSize = 20;

            theme.GetComponent<LanguageLabel>().labelKey = creditType[index].TypeName;
            theme.GetComponent<LanguageLabel>().ChangeLabel(currentLanguage);

            theme.GetComponent<RectTransform>().pivot = new Vector2(-1, 1);
            theme.GetComponent<RectTransform>().anchoredPosition = new Vector2(-384.5f, HalfCreditPanelHigh(creditType[index].CreditList));
            theme.GetComponent<RectTransform>().sizeDelta = new Vector2(134.5f, 50);

            for (int i = 0; i < creditType[index].CreditList.Length; i++)
            {
                float yOffset = (creditType[index].CreditList.Length - i * 2 - 1) * 27.5f;

                Transform name = new GameObject("name_" + i, typeof(Image)).transform;
                name.SetParent(creditPanel);

                name.GetComponent<Image>().sprite = creditSystem.creditUIBackground;
                name.GetComponent<Image>().type = Image.Type.Sliced;

                name.GetComponent<RectTransform>().anchoredPosition = new Vector2(-23, yOffset);
                name.GetComponent<RectTransform>().sizeDelta = new Vector2(175, 50);

                GameObject nameLabel = new GameObject("Text", typeof(Text), typeof(LanguageLabel));
                nameLabel.transform.SetParent(name);

                nameLabel.GetComponent<Text>().font = creditFont;
                nameLabel.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
                nameLabel.GetComponent<Text>().resizeTextForBestFit = true;
                nameLabel.GetComponent<Text>().resizeTextMaxSize = 20;
                nameLabel.GetComponent<Text>().color = Color.black;

                nameLabel.GetComponent<LanguageLabel>().labelKey = creditType[index].CreditList[i].Name;
                nameLabel.GetComponent<LanguageLabel>().ChangeLabel(currentLanguage);

                nameLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                nameLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(175, 50);

                Transform userName = new GameObject("userName_" + i, typeof(Image)).transform;
                userName.SetParent(creditPanel);

                userName.GetComponent<Image>().sprite = creditSystem.creditUIBackground;
                userName.GetComponent<Image>().type = Image.Type.Sliced;

                userName.GetComponent<RectTransform>().anchoredPosition = new Vector2(157.5f, yOffset);
                userName.GetComponent<RectTransform>().sizeDelta = new Vector2(175, 50);

                GameObject userNameLabel = new GameObject("Text", typeof(Text));
                userNameLabel.transform.SetParent(userName);

                userNameLabel.GetComponent<Text>().text = creditType[index].CreditList[i].Username;
                userNameLabel.GetComponent<Text>().font = creditFont;
                userNameLabel.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
                userNameLabel.GetComponent<Text>().resizeTextForBestFit = true;
                userNameLabel.GetComponent<Text>().resizeTextMaxSize = 20;
                userNameLabel.GetComponent<Text>().color = Color.black;

                userNameLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                userNameLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(175, 50);
            }

            if (index < creditType.Length - 1) positionY -= HalfCreditPanelHigh(creditType[index].CreditList) + 5 + HalfCreditPanelHigh(creditType[index + 1].CreditList);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (creditSystem == null) creditSystem = FindAnyObjectByType<CreditSystem>();
        SpawnCreditUI();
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
