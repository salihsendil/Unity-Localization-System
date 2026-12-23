using TMPro;
using UnityEngine;
using UnityEngine.Localization.Tables;
using Zenject;

public class DialogueContoller : MonoBehaviour
{
    [Inject] private LocalizationService localizationService;

    [SerializeField] private CustomTestSO customTestSO;
    [SerializeField] private int currentIndex = 0;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TableReference tableReference;


    private void Start()
    {
        localizationService.OnLanguageChanged += LanguageChanged;

        string text = GetTextLocalizatedText();
        SetDialogueText(text);
    }

    private void OnDisable()
    {
        localizationService.OnLanguageChanged -= LanguageChanged;
    }

    private void SetDialogueText(string text)
    {
        dialogueText.text = text;
    }

    private string GetTextLocalizatedText()
    {
        CustomSOElement element = customTestSO.list[currentIndex];
        return element.stringValue.GetLocalizedString();
    }

    private void LanguageChanged()
    {
        SetDialogueText(GetTextLocalizatedText());
    }

    public void GetNextText()
    {
        currentIndex++;

        if (currentIndex >= customTestSO.list.Count)
            currentIndex = 0;

        string text = GetTextLocalizatedText();
        SetDialogueText(text);
    }

}
