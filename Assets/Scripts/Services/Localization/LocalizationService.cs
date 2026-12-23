using System;
using UnityEngine;
using UnityEngine.Localization.Settings;
using Zenject;

public class LocalizationService : IInitializable, ISaveable
{
    [Inject] private SaveService saveService;

    private LanguageTypes currentLanguage;

    public SaveType GetSaveType => SaveType.UserData;


    public event Action OnLanguageChanged;


    public void Initialize()
    {
        //LoadData();
    }

    public void LoadData()
    {
        Debug.Log($"loading data on: {ToString()}");
        UserData userData = saveService.TryGetData<UserData>(GetSaveType);
        if (userData == null || userData.SelectedLanguage == LanguageTypes.NotSpecified)
            return;

        currentLanguage = userData.SelectedLanguage;
        SetLanguage();
    }

    public void SaveData()
    {
        UserData userData = new();
        userData.SelectedLanguage = currentLanguage;
        saveService.UpdateData(GetSaveType, userData);
        saveService.Save(GetSaveType);
    }

    private void SetLanguage()
    {
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.LocaleName.Equals(currentLanguage.ToString()))
            {
                LocalizationSettings.SelectedLocale = locale;
                OnLanguageChanged?.Invoke();
                Debug.Log($"Language set to: { locale.name}.");
                return;
            }
        }

        Debug.LogWarning($"Locale not found: {currentLanguage.ToString()}");
    }

    public void SetLanguage(LanguageTypes language)
    {
        currentLanguage = language;
        SetLanguage();
        SaveData();
    }
}
