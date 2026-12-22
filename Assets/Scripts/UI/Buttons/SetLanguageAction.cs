using UnityEngine;

[RequireComponent(typeof(UIButtonHandler))]
public class SetLanguageAction : BaseUIButtonAction
{
    [SerializeField] private LanguageTypes language;
    public override void Execute()
    {
        LocalizationService.SetLanguage(language);
    }
}
