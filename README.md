A lightweight localization service for Unity.

### Features
- `LanguageTypes` enum for supported languages.
- `LocalizationService` for language selection and persistence.

### Requirements
- Unity Localization package.
- Zenject (required for dependency injection).
- Custom `SaveService` (not included). You can get it here: [Unity Save Service](https://github.com/salihsendil/Unity-Save-Service).

### Notes
`SaveService` is optional. If you want to use your own save system or don't need persistence, you'll need to modify `LocalizationService` accordingly.
