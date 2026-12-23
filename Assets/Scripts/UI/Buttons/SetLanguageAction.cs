using UnityEngine;
using Zenject;

[RequireComponent(typeof(UIButtonHandler))]
public class SetLanguageAction : BaseUIButtonAction
{
    [Inject] private LocalizationService localizationService;
    [SerializeField] private LanguageTypes language;

    public override void Execute()
    {
        localizationService.SetLanguage(language);
    }
}
