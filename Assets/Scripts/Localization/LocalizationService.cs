using UnityEngine;
using UnityEngine.Localization.Settings;

public static class LocalizationService
{
    public static void SetLanguage(LanguageTypes language)
    {
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.LocaleName.Equals(language.ToString()))
            {
                LocalizationSettings.SelectedLocale = locale;
                Debug.Log($"Language set to: { locale.name}.");
                return;
            }
        }

        Debug.LogWarning($"Locale not found{language.ToString()}");
    }
}
